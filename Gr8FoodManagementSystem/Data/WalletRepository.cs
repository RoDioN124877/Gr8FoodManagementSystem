using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class WalletRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public WalletRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public decimal GetWalletBalance(int customerUserId)
    {
        return Convert.ToDecimal(_databaseHelper.ExecuteScalar(
            "SELECT ISNULL(WalletBalance, 0) FROM UserProfiles WHERE UserId = @UserId;",
            new SqlParameter("@UserId", customerUserId)) ?? 0m);
    }

    public decimal TopUpWallet(int customerUserId, decimal amount)
    {
        ValidationHelper.EnsurePositive(amount, "Top-up amount");

        return _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            var currentBalance = GetWalletBalance(connection, transaction, customerUserId);
            var newBalance = currentBalance + amount;

            using var updateBalanceCommand = DatabaseHelper.CreateCommand(
                @"UPDATE UserProfiles
                  SET WalletBalance = @WalletBalance
                  WHERE UserId = @UserId;",
                connection,
                transaction,
                new SqlParameter("@WalletBalance", newBalance),
                new SqlParameter("@UserId", customerUserId));

            if (updateBalanceCommand.ExecuteNonQuery() == 0)
            {
                throw new BusinessException("Customer wallet was not found.");
            }

            using var insertTransactionCommand = DatabaseHelper.CreateCommand(
                @"INSERT INTO WalletTransactions
                    (CustomerUserId, TransactionType, Amount, BalanceAfter, ReferenceOrderId, Notes, TransactionDate)
                  VALUES
                    (@CustomerUserId, @TransactionType, @Amount, @BalanceAfter, NULL, @Notes, GETDATE());",
                connection,
                transaction,
                new SqlParameter("@CustomerUserId", customerUserId),
                new SqlParameter("@TransactionType", ApplicationConstants.WalletTransactionTypes.TopUp),
                new SqlParameter("@Amount", amount),
                new SqlParameter("@BalanceAfter", newBalance),
                new SqlParameter("@Notes", "Customer wallet top-up"));
            insertTransactionCommand.ExecuteNonQuery();

            return newBalance;
        });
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
}
