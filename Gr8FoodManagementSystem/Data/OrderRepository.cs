using System.Data;
using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class OrderRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public OrderRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public int CreateOrder(int customerUserId, IEnumerable<CartItem> cartItems)
    {
        var orderItems = cartItems.ToList();
        if (orderItems.Count == 0)
        {
            throw new BusinessException("Please add at least one item before placing an order.");
        }

        return _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            var verifiedItems = new List<CartItem>();
            decimal totalAmount = 0;

            foreach (var cartItem in orderItems)
            {
                ValidationHelper.EnsurePositive(cartItem.Quantity, "Quantity");

                using var itemCommand = DatabaseHelper.CreateCommand(
                    @"SELECT
                        mi.MenuItemId,
                        mi.ItemName,
                        mi.Price,
                        mi.IsAvailable,
                        c.CategoryName
                      FROM MenuItems mi
                      INNER JOIN Categories c ON c.CategoryId = mi.CategoryId
                      WHERE mi.MenuItemId = @MenuItemId;",
                    connection,
                    transaction,
                    new SqlParameter("@MenuItemId", cartItem.MenuItemId));

                using var reader = itemCommand.ExecuteReader();
                if (!reader.Read())
                {
                    throw new BusinessException("One of the selected menu items no longer exists.");
                }

                if (!Convert.ToBoolean(reader["IsAvailable"]))
                {
                    throw new BusinessException("One of the selected menu items is currently unavailable.");
                }

                verifiedItems.Add(new CartItem
                {
                    MenuItemId = Convert.ToInt32(reader["MenuItemId"]),
                    ItemName = Convert.ToString(reader["ItemName"]) ?? string.Empty,
                    CategoryName = Convert.ToString(reader["CategoryName"]) ?? string.Empty,
                    Quantity = cartItem.Quantity,
                    UnitPrice = Convert.ToDecimal(reader["Price"])
                });
            }

            foreach (var item in verifiedItems)
            {
                totalAmount += item.LineTotal;
            }

            var currentBalance = GetWalletBalance(connection, transaction, customerUserId);
            if (currentBalance < totalAmount)
            {
                throw new BusinessException("Insufficient wallet balance. Please top up before ordering.");
            }

            using var insertOrderCommand = DatabaseHelper.CreateCommand(
                @"INSERT INTO Orders (CustomerUserId, AssignedChefUserId, Status, TotalAmount, OrderDate, LastUpdated)
                  VALUES (@CustomerUserId, NULL, @Status, @TotalAmount, GETDATE(), GETDATE());
                  SELECT CAST(SCOPE_IDENTITY() AS INT);",
                connection,
                transaction,
                new SqlParameter("@CustomerUserId", customerUserId),
                new SqlParameter("@Status", ApplicationConstants.OrderStatuses.Pending),
                new SqlParameter("@TotalAmount", totalAmount));

            var orderId = Convert.ToInt32(insertOrderCommand.ExecuteScalar());

            foreach (var item in verifiedItems)
            {
                using var insertOrderItemCommand = DatabaseHelper.CreateCommand(
                    @"INSERT INTO OrderItems (OrderId, MenuItemId, Quantity, UnitPrice, LineTotal)
                      VALUES (@OrderId, @MenuItemId, @Quantity, @UnitPrice, @LineTotal);",
                    connection,
                    transaction,
                    new SqlParameter("@OrderId", orderId),
                    new SqlParameter("@MenuItemId", item.MenuItemId),
                    new SqlParameter("@Quantity", item.Quantity),
                    new SqlParameter("@UnitPrice", item.UnitPrice),
                    new SqlParameter("@LineTotal", item.LineTotal));
                insertOrderItemCommand.ExecuteNonQuery();
            }

            var newBalance = currentBalance - totalAmount;
            UpdateWalletBalance(connection, transaction, customerUserId, newBalance);
            AddWalletTransaction(
                connection,
                transaction,
                customerUserId,
                ApplicationConstants.WalletTransactionTypes.Payment,
                totalAmount,
                newBalance,
                orderId,
                "Order payment");

            return orderId;
        });
    }

    public void CancelOrder(int orderId, int customerUserId)
    {
        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            using var getOrderCommand = DatabaseHelper.CreateCommand(
                @"SELECT Status, TotalAmount
                  FROM Orders
                  WHERE OrderId = @OrderId AND CustomerUserId = @CustomerUserId;",
                connection,
                transaction,
                new SqlParameter("@OrderId", orderId),
                new SqlParameter("@CustomerUserId", customerUserId));

            using var reader = getOrderCommand.ExecuteReader();
            if (!reader.Read())
            {
                throw new BusinessException("Order was not found.");
            }

            var currentStatus = Convert.ToString(reader["Status"]) ?? string.Empty;
            var totalAmount = Convert.ToDecimal(reader["TotalAmount"]);

            if (currentStatus == ApplicationConstants.OrderStatuses.Cancelled)
            {
                throw new BusinessException("This order has already been cancelled.");
            }

            if (currentStatus == ApplicationConstants.OrderStatuses.Completed)
            {
                throw new BusinessException("Completed orders cannot be cancelled.");
            }

            reader.Close();

            using var updateOrderCommand = DatabaseHelper.CreateCommand(
                @"UPDATE Orders
                  SET Status = @Status,
                      LastUpdated = GETDATE()
                  WHERE OrderId = @OrderId;",
                connection,
                transaction,
                new SqlParameter("@Status", ApplicationConstants.OrderStatuses.Cancelled),
                new SqlParameter("@OrderId", orderId));
            updateOrderCommand.ExecuteNonQuery();

            var currentBalance = GetWalletBalance(connection, transaction, customerUserId);
            var newBalance = currentBalance + totalAmount;
            UpdateWalletBalance(connection, transaction, customerUserId, newBalance);
            AddWalletTransaction(
                connection,
                transaction,
                customerUserId,
                ApplicationConstants.WalletTransactionTypes.Refund,
                totalAmount,
                newBalance,
                orderId,
                "Order cancellation refund");

            return true;
        });
    }

    public void UpdateOrderStatus(int orderId, int chefUserId, string newStatus)
    {
        var allowedStatuses = new[]
        {
            ApplicationConstants.OrderStatuses.Pending,
            ApplicationConstants.OrderStatuses.InProgress,
            ApplicationConstants.OrderStatuses.Completed
        };

        if (!allowedStatuses.Contains(newStatus))
        {
            throw new BusinessException("Invalid order status.");
        }

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            using var getOrderCommand = DatabaseHelper.CreateCommand(
                "SELECT Status FROM Orders WHERE OrderId = @OrderId;",
                connection,
                transaction,
                new SqlParameter("@OrderId", orderId));

            var currentStatus = Convert.ToString(getOrderCommand.ExecuteScalar()) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(currentStatus))
            {
                throw new BusinessException("Order was not found.");
            }

            if (currentStatus == ApplicationConstants.OrderStatuses.Cancelled)
            {
                throw new BusinessException("Cancelled orders cannot be updated.");
            }

            if (currentStatus == ApplicationConstants.OrderStatuses.Completed && newStatus != ApplicationConstants.OrderStatuses.Completed)
            {
                throw new BusinessException("Completed orders cannot move back to an earlier status.");
            }

            using var updateOrderCommand = DatabaseHelper.CreateCommand(
                @"UPDATE Orders
                  SET AssignedChefUserId = @ChefUserId,
                      Status = @Status,
                      LastUpdated = GETDATE()
                  WHERE OrderId = @OrderId;",
                connection,
                transaction,
                new SqlParameter("@ChefUserId", chefUserId),
                new SqlParameter("@Status", newStatus),
                new SqlParameter("@OrderId", orderId));
            updateOrderCommand.ExecuteNonQuery();

            return true;
        });
    }

    public DataTable GetOrdersForChef()
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                o.OrderId,
                o.OrderDate,
                cp.FullName AS CustomerName,
                ISNULL(chp.FullName, 'Not Assigned') AS ChefName,
                o.Status,
                o.TotalAmount
              FROM Orders o
              INNER JOIN UserProfiles cp ON cp.UserId = o.CustomerUserId
              LEFT JOIN UserProfiles chp ON chp.UserId = o.AssignedChefUserId
              ORDER BY o.OrderDate DESC, o.OrderId DESC;");
    }

    public DataTable GetOrdersForCustomer(int customerUserId)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                o.OrderId,
                o.OrderDate,
                ISNULL(chp.FullName, 'Not Assigned') AS ChefName,
                o.Status,
                o.TotalAmount,
                CASE WHEN f.FeedbackId IS NULL THEN 'No' ELSE 'Yes' END AS FeedbackSent
              FROM Orders o
              LEFT JOIN UserProfiles chp ON chp.UserId = o.AssignedChefUserId
              LEFT JOIN Feedback f ON f.OrderId = o.OrderId
              WHERE o.CustomerUserId = @CustomerUserId
              ORDER BY o.OrderDate DESC, o.OrderId DESC;",
            new SqlParameter("@CustomerUserId", customerUserId));
    }

    private static decimal GetWalletBalance(SqlConnection connection, SqlTransaction transaction, int customerUserId)
    {
        using var command = DatabaseHelper.CreateCommand(
            "SELECT ISNULL(WalletBalance, 0) FROM UserProfiles WHERE UserId = @UserId;",
            connection,
            transaction,
            new SqlParameter("@UserId", customerUserId));
        return Convert.ToDecimal(command.ExecuteScalar() ?? 0m);
    }

    private static void UpdateWalletBalance(SqlConnection connection, SqlTransaction transaction, int customerUserId, decimal newBalance)
    {
        using var command = DatabaseHelper.CreateCommand(
            @"UPDATE UserProfiles
              SET WalletBalance = @WalletBalance
              WHERE UserId = @UserId;",
            connection,
            transaction,
            new SqlParameter("@WalletBalance", newBalance),
            new SqlParameter("@UserId", customerUserId));
        command.ExecuteNonQuery();
    }

    private static void AddWalletTransaction(
        SqlConnection connection,
        SqlTransaction transaction,
        int customerUserId,
        string transactionType,
        decimal amount,
        decimal balanceAfter,
        int orderId,
        string notes)
    {
        using var command = DatabaseHelper.CreateCommand(
            @"INSERT INTO WalletTransactions
                (CustomerUserId, TransactionType, Amount, BalanceAfter, ReferenceOrderId, Notes, TransactionDate)
              VALUES
                (@CustomerUserId, @TransactionType, @Amount, @BalanceAfter, @ReferenceOrderId, @Notes, GETDATE());",
            connection,
            transaction,
            new SqlParameter("@CustomerUserId", customerUserId),
            new SqlParameter("@TransactionType", transactionType),
            new SqlParameter("@Amount", amount),
            new SqlParameter("@BalanceAfter", balanceAfter),
            new SqlParameter("@ReferenceOrderId", orderId),
            new SqlParameter("@Notes", notes));
        command.ExecuteNonQuery();
    }
}
