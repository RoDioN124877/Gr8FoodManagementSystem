using System.Data;
using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class ReportRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public ReportRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public DataTable GetSalesReport(int month, int year, int categoryId, int chefUserId)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                o.OrderId,
                o.OrderDate,
                cp.FullName AS CustomerName,
                ISNULL(chp.FullName, 'Not Assigned') AS ChefName,
                c.CategoryName,
                mi.ItemName,
                oi.Quantity,
                oi.UnitPrice,
                oi.LineTotal
              FROM Orders o
              INNER JOIN OrderItems oi ON oi.OrderId = o.OrderId
              INNER JOIN MenuItems mi ON mi.MenuItemId = oi.MenuItemId
              INNER JOIN Categories c ON c.CategoryId = mi.CategoryId
              INNER JOIN UserProfiles cp ON cp.UserId = o.CustomerUserId
              LEFT JOIN UserProfiles chp ON chp.UserId = o.AssignedChefUserId
              WHERE o.Status = @CompletedStatus
                AND (@Month = 0 OR MONTH(o.OrderDate) = @Month)
                AND (@Year = 0 OR YEAR(o.OrderDate) = @Year)
                AND (@CategoryId = 0 OR c.CategoryId = @CategoryId)
                AND (@ChefUserId = 0 OR o.AssignedChefUserId = @ChefUserId)
              ORDER BY o.OrderDate DESC, o.OrderId DESC;",
            new SqlParameter("@CompletedStatus", ApplicationConstants.OrderStatuses.Completed),
            new SqlParameter("@Month", month),
            new SqlParameter("@Year", year),
            new SqlParameter("@CategoryId", categoryId),
            new SqlParameter("@ChefUserId", chefUserId));
    }

    public DataTable GetWalletReport(int customerUserId, int month, int year)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                wt.WalletTransactionId,
                cp.FullName AS CustomerName,
                wt.TransactionType,
                wt.Amount,
                wt.BalanceAfter,
                wt.ReferenceOrderId,
                wt.Notes,
                wt.TransactionDate
              FROM WalletTransactions wt
              INNER JOIN UserProfiles cp ON cp.UserId = wt.CustomerUserId
              WHERE (@CustomerUserId = 0 OR wt.CustomerUserId = @CustomerUserId)
                AND (@Month = 0 OR MONTH(wt.TransactionDate) = @Month)
                AND (@Year = 0 OR YEAR(wt.TransactionDate) = @Year)
              ORDER BY wt.TransactionDate DESC, wt.WalletTransactionId DESC;",
            new SqlParameter("@CustomerUserId", customerUserId),
            new SqlParameter("@Month", month),
            new SqlParameter("@Year", year));
    }
}
