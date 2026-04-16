using System.Data;
using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class FeedbackRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public FeedbackRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public DataTable GetFeedbackForManager()
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                f.FeedbackId,
                f.OrderId,
                cp.FullName AS CustomerName,
                f.Comments,
                f.CreatedAt,
                ISNULL(fr.ResponseText, '') AS ResponseText,
                ISNULL(mp.FullName, '') AS ManagerName,
                fr.ResponseDate
              FROM Feedback f
              INNER JOIN UserProfiles cp ON cp.UserId = f.CustomerUserId
              LEFT JOIN FeedbackResponses fr ON fr.FeedbackId = f.FeedbackId
              LEFT JOIN UserProfiles mp ON mp.UserId = fr.ManagerUserId
              ORDER BY f.CreatedAt DESC;");
    }

    public DataTable GetCompletedOrdersForFeedback(int customerUserId)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                o.OrderId,
                o.OrderDate,
                o.TotalAmount,
                CASE WHEN f.FeedbackId IS NULL THEN 'No' ELSE 'Yes' END AS FeedbackSent
              FROM Orders o
              LEFT JOIN Feedback f ON f.OrderId = o.OrderId
              WHERE o.CustomerUserId = @CustomerUserId
                AND o.Status = @CompletedStatus
              ORDER BY o.OrderDate DESC;",
            new SqlParameter("@CustomerUserId", customerUserId),
            new SqlParameter("@CompletedStatus", ApplicationConstants.OrderStatuses.Completed));
    }

    public void SubmitFeedback(int orderId, int customerUserId, string comments)
    {
        ValidationHelper.EnsureNotEmpty(comments, "Feedback");

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            using var verifyCommand = DatabaseHelper.CreateCommand(
                @"SELECT Status
                  FROM Orders
                  WHERE OrderId = @OrderId AND CustomerUserId = @CustomerUserId;",
                connection,
                transaction,
                new SqlParameter("@OrderId", orderId),
                new SqlParameter("@CustomerUserId", customerUserId));

            var status = Convert.ToString(verifyCommand.ExecuteScalar()) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(status))
            {
                throw new BusinessException("Completed order was not found for feedback.");
            }

            if (status != ApplicationConstants.OrderStatuses.Completed)
            {
                throw new BusinessException("Feedback can only be sent after the chef marks the order as completed.");
            }

            using var existsCommand = DatabaseHelper.CreateCommand(
                "SELECT COUNT(*) FROM Feedback WHERE OrderId = @OrderId;",
                connection,
                transaction,
                new SqlParameter("@OrderId", orderId));

            if (Convert.ToInt32(existsCommand.ExecuteScalar() ?? 0) > 0)
            {
                throw new BusinessException("Feedback has already been submitted for this order.");
            }

            using var insertCommand = DatabaseHelper.CreateCommand(
                @"INSERT INTO Feedback (OrderId, CustomerUserId, Comments, CreatedAt)
                  VALUES (@OrderId, @CustomerUserId, @Comments, GETDATE());",
                connection,
                transaction,
                new SqlParameter("@OrderId", orderId),
                new SqlParameter("@CustomerUserId", customerUserId),
                new SqlParameter("@Comments", comments));
            insertCommand.ExecuteNonQuery();

            return true;
        });
    }

    public void SaveManagerResponse(int feedbackId, int managerUserId, string responseText)
    {
        ValidationHelper.EnsureNotEmpty(responseText, "Response");

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            using var verifyCommand = DatabaseHelper.CreateCommand(
                "SELECT COUNT(*) FROM Feedback WHERE FeedbackId = @FeedbackId;",
                connection,
                transaction,
                new SqlParameter("@FeedbackId", feedbackId));

            if (Convert.ToInt32(verifyCommand.ExecuteScalar() ?? 0) == 0)
            {
                throw new BusinessException("Feedback was not found.");
            }

            using var existsCommand = DatabaseHelper.CreateCommand(
                "SELECT COUNT(*) FROM FeedbackResponses WHERE FeedbackId = @FeedbackId;",
                connection,
                transaction,
                new SqlParameter("@FeedbackId", feedbackId));

            if (Convert.ToInt32(existsCommand.ExecuteScalar() ?? 0) == 0)
            {
                using var insertCommand = DatabaseHelper.CreateCommand(
                    @"INSERT INTO FeedbackResponses (FeedbackId, ManagerUserId, ResponseText, ResponseDate)
                      VALUES (@FeedbackId, @ManagerUserId, @ResponseText, GETDATE());",
                    connection,
                    transaction,
                    new SqlParameter("@FeedbackId", feedbackId),
                    new SqlParameter("@ManagerUserId", managerUserId),
                    new SqlParameter("@ResponseText", responseText));
                insertCommand.ExecuteNonQuery();
            }
            else
            {
                using var updateCommand = DatabaseHelper.CreateCommand(
                    @"UPDATE FeedbackResponses
                      SET ManagerUserId = @ManagerUserId,
                          ResponseText = @ResponseText,
                          ResponseDate = GETDATE()
                      WHERE FeedbackId = @FeedbackId;",
                    connection,
                    transaction,
                    new SqlParameter("@ManagerUserId", managerUserId),
                    new SqlParameter("@ResponseText", responseText),
                    new SqlParameter("@FeedbackId", feedbackId));
                updateCommand.ExecuteNonQuery();
            }

            return true;
        });
    }
}
