using System.Data;
using Microsoft.Data.SqlClient;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Data;

public class UserRepository
{
    private readonly DatabaseHelper _databaseHelper;

    public UserRepository(DatabaseHelper databaseHelper)
    {
        _databaseHelper = databaseHelper;
    }

    public LoggedInUser? GetByCredentials(string loginId, string password)
    {
        var table = _databaseHelper.ExecuteDataTable(
            @"SELECT TOP 1
                u.UserId,
                u.RoleId,
                r.RoleName,
                u.LoginId,
                ISNULL(p.FullName, u.LoginId) AS FullName,
                ISNULL(p.WalletBalance, 0) AS WalletBalance
              FROM Users u
              INNER JOIN Roles r ON r.RoleId = u.RoleId
              LEFT JOIN UserProfiles p ON p.UserId = u.UserId
              WHERE u.LoginId = @LoginId AND u.[Password] = @Password AND u.IsActive = 1;",
            new SqlParameter("@LoginId", loginId),
            new SqlParameter("@Password", password));

        if (table.Rows.Count == 0)
        {
            return null;
        }

        return MapLoggedInUser(table.Rows[0]);
    }

    public LoggedInUser? GetLoggedInUserById(int userId)
    {
        var table = _databaseHelper.ExecuteDataTable(
            @"SELECT TOP 1
                u.UserId,
                u.RoleId,
                r.RoleName,
                u.LoginId,
                ISNULL(p.FullName, u.LoginId) AS FullName,
                ISNULL(p.WalletBalance, 0) AS WalletBalance
              FROM Users u
              INNER JOIN Roles r ON r.RoleId = u.RoleId
              LEFT JOIN UserProfiles p ON p.UserId = u.UserId
              WHERE u.UserId = @UserId;",
            new SqlParameter("@UserId", userId));

        if (table.Rows.Count == 0)
        {
            return null;
        }

        return MapLoggedInUser(table.Rows[0]);
    }

    public DataTable GetUsers()
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                u.UserId,
                u.LoginId,
                r.RoleName,
                p.FullName,
                p.Email,
                p.Phone,
                p.Address,
                p.WalletBalance,
                u.IsActive
              FROM Users u
              INNER JOIN Roles r ON r.RoleId = u.RoleId
              LEFT JOIN UserProfiles p ON p.UserId = u.UserId
              ORDER BY r.RoleName, p.FullName, u.LoginId;");
    }

    public DataTable GetRoles()
    {
        return _databaseHelper.ExecuteDataTable("SELECT RoleId, RoleName FROM Roles ORDER BY RoleId;");
    }

    public DataTable GetUsersByRole(string roleName)
    {
        return _databaseHelper.ExecuteDataTable(
            @"SELECT
                u.UserId,
                ISNULL(p.FullName, u.LoginId) AS FullName
              FROM Users u
              INNER JOIN Roles r ON r.RoleId = u.RoleId
              LEFT JOIN UserProfiles p ON p.UserId = u.UserId
              WHERE r.RoleName = @RoleName AND u.IsActive = 1
              ORDER BY FullName;",
            new SqlParameter("@RoleName", roleName));
    }

    public (User User, UserProfile Profile, string RoleName) GetUserDetails(int userId)
    {
        var table = _databaseHelper.ExecuteDataTable(
            @"SELECT TOP 1
                u.UserId,
                u.RoleId,
                u.LoginId,
                u.[Password],
                u.IsActive,
                r.RoleName,
                ISNULL(p.FullName, '') AS FullName,
                ISNULL(p.Email, '') AS Email,
                ISNULL(p.Phone, '') AS Phone,
                ISNULL(p.Address, '') AS Address,
                ISNULL(p.WalletBalance, 0) AS WalletBalance
              FROM Users u
              INNER JOIN Roles r ON r.RoleId = u.RoleId
              LEFT JOIN UserProfiles p ON p.UserId = u.UserId
              WHERE u.UserId = @UserId;",
            new SqlParameter("@UserId", userId));

        if (table.Rows.Count == 0)
        {
            throw new BusinessException("User was not found.");
        }

        var row = table.Rows[0];
        var user = new User
        {
            UserId = Convert.ToInt32(row["UserId"]),
            RoleId = Convert.ToInt32(row["RoleId"]),
            LoginId = Convert.ToString(row["LoginId"]) ?? string.Empty,
            Password = Convert.ToString(row["Password"]) ?? string.Empty,
            IsActive = Convert.ToBoolean(row["IsActive"])
        };

        var profile = new UserProfile
        {
            UserId = user.UserId,
            FullName = Convert.ToString(row["FullName"]) ?? string.Empty,
            Email = Convert.ToString(row["Email"]) ?? string.Empty,
            Phone = Convert.ToString(row["Phone"]) ?? string.Empty,
            Address = Convert.ToString(row["Address"]) ?? string.Empty,
            WalletBalance = Convert.ToDecimal(row["WalletBalance"])
        };

        return (user, profile, Convert.ToString(row["RoleName"]) ?? string.Empty);
    }

    public void SaveUser(User user, UserProfile profile)
    {
        ValidationHelper.EnsureNotEmpty(user.LoginId, "Login ID");
        ValidationHelper.EnsureNotEmpty(user.Password, "Password");
        ValidationHelper.EnsureNotEmpty(profile.FullName, "Full name");
        ValidationHelper.EnsureNonNegative(profile.WalletBalance, "Wallet balance");

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            EnsureUniqueLogin(connection, transaction, user.LoginId, user.UserId);

            if (user.UserId == 0)
            {
                using var insertUserCommand = DatabaseHelper.CreateCommand(
                    @"INSERT INTO Users (RoleId, LoginId, [Password], IsActive, CreatedAt)
                      VALUES (@RoleId, @LoginId, @Password, @IsActive, GETDATE());
                      SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    connection,
                    transaction,
                    new SqlParameter("@RoleId", user.RoleId),
                    new SqlParameter("@LoginId", user.LoginId),
                    new SqlParameter("@Password", user.Password),
                    new SqlParameter("@IsActive", user.IsActive));

                user.UserId = Convert.ToInt32(insertUserCommand.ExecuteScalar());

                using var insertProfileCommand = DatabaseHelper.CreateCommand(
                    @"INSERT INTO UserProfiles (UserId, FullName, Email, Phone, Address, WalletBalance)
                      VALUES (@UserId, @FullName, @Email, @Phone, @Address, @WalletBalance);",
                    connection,
                    transaction,
                    new SqlParameter("@UserId", user.UserId),
                    new SqlParameter("@FullName", profile.FullName),
                    new SqlParameter("@Email", profile.Email),
                    new SqlParameter("@Phone", profile.Phone),
                    new SqlParameter("@Address", profile.Address),
                    new SqlParameter("@WalletBalance", profile.WalletBalance));

                insertProfileCommand.ExecuteNonQuery();
            }
            else
            {
                using var updateUserCommand = DatabaseHelper.CreateCommand(
                    @"UPDATE Users
                      SET RoleId = @RoleId,
                          LoginId = @LoginId,
                          [Password] = @Password,
                          IsActive = @IsActive
                      WHERE UserId = @UserId;",
                    connection,
                    transaction,
                    new SqlParameter("@RoleId", user.RoleId),
                    new SqlParameter("@LoginId", user.LoginId),
                    new SqlParameter("@Password", user.Password),
                    new SqlParameter("@IsActive", user.IsActive),
                    new SqlParameter("@UserId", user.UserId));

                if (updateUserCommand.ExecuteNonQuery() == 0)
                {
                    throw new BusinessException("User update failed because the user was not found.");
                }

                using var updateProfileCommand = DatabaseHelper.CreateCommand(
                    @"UPDATE UserProfiles
                      SET FullName = @FullName,
                          Email = @Email,
                          Phone = @Phone,
                          Address = @Address,
                          WalletBalance = @WalletBalance
                      WHERE UserId = @UserId;",
                    connection,
                    transaction,
                    new SqlParameter("@FullName", profile.FullName),
                    new SqlParameter("@Email", profile.Email),
                    new SqlParameter("@Phone", profile.Phone),
                    new SqlParameter("@Address", profile.Address),
                    new SqlParameter("@WalletBalance", profile.WalletBalance),
                    new SqlParameter("@UserId", user.UserId));

                updateProfileCommand.ExecuteNonQuery();
            }

            return true;
        });
    }

    public void DeleteUser(int userId, int currentUserId)
    {
        if (userId == currentUserId)
        {
            throw new BusinessException("You cannot remove your own account while you are logged in.");
        }

        var dependencyCount = Convert.ToInt32(_databaseHelper.ExecuteScalar(
            @"SELECT
                (SELECT COUNT(*) FROM Orders WHERE CustomerUserId = @UserId OR AssignedChefUserId = @UserId) +
                (SELECT COUNT(*) FROM WalletTransactions WHERE CustomerUserId = @UserId) +
                (SELECT COUNT(*) FROM Feedback WHERE CustomerUserId = @UserId) +
                (SELECT COUNT(*) FROM FeedbackResponses WHERE ManagerUserId = @UserId);",
            new SqlParameter("@UserId", userId)) ?? 0);

        if (dependencyCount > 0)
        {
            throw new BusinessException("This user has related records. Deactivate the account instead of deleting it.");
        }

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            using var deleteProfileCommand = DatabaseHelper.CreateCommand(
                "DELETE FROM UserProfiles WHERE UserId = @UserId;",
                connection,
                transaction,
                new SqlParameter("@UserId", userId));
            deleteProfileCommand.ExecuteNonQuery();

            using var deleteUserCommand = DatabaseHelper.CreateCommand(
                "DELETE FROM Users WHERE UserId = @UserId;",
                connection,
                transaction,
                new SqlParameter("@UserId", userId));

            if (deleteUserCommand.ExecuteNonQuery() == 0)
            {
                throw new BusinessException("User was not found.");
            }

            return true;
        });
    }

    public void UpdateOwnProfile(int userId, string loginId, string password, UserProfile profile)
    {
        ValidationHelper.EnsureNotEmpty(loginId, "Login ID");
        ValidationHelper.EnsureNotEmpty(password, "Password");
        ValidationHelper.EnsureNotEmpty(profile.FullName, "Full name");

        _databaseHelper.ExecuteInTransaction((connection, transaction) =>
        {
            EnsureUniqueLogin(connection, transaction, loginId, userId);

            using var updateUserCommand = DatabaseHelper.CreateCommand(
                @"UPDATE Users
                  SET LoginId = @LoginId,
                      [Password] = @Password
                  WHERE UserId = @UserId;",
                connection,
                transaction,
                new SqlParameter("@LoginId", loginId),
                new SqlParameter("@Password", password),
                new SqlParameter("@UserId", userId));
            updateUserCommand.ExecuteNonQuery();

            using var updateProfileCommand = DatabaseHelper.CreateCommand(
                @"UPDATE UserProfiles
                  SET FullName = @FullName,
                      Email = @Email,
                      Phone = @Phone,
                      Address = @Address
                  WHERE UserId = @UserId;",
                connection,
                transaction,
                new SqlParameter("@FullName", profile.FullName),
                new SqlParameter("@Email", profile.Email),
                new SqlParameter("@Phone", profile.Phone),
                new SqlParameter("@Address", profile.Address),
                new SqlParameter("@UserId", userId));
            updateProfileCommand.ExecuteNonQuery();

            return true;
        });
    }

    private static LoggedInUser MapLoggedInUser(DataRow row)
    {
        return new LoggedInUser
        {
            UserId = Convert.ToInt32(row["UserId"]),
            RoleId = Convert.ToInt32(row["RoleId"]),
            RoleName = Convert.ToString(row["RoleName"]) ?? string.Empty,
            LoginId = Convert.ToString(row["LoginId"]) ?? string.Empty,
            FullName = Convert.ToString(row["FullName"]) ?? string.Empty,
            WalletBalance = Convert.ToDecimal(row["WalletBalance"])
        };
    }

    private static void EnsureUniqueLogin(SqlConnection connection, SqlTransaction transaction, string loginId, int currentUserId)
    {
        using var command = DatabaseHelper.CreateCommand(
            @"SELECT COUNT(*) FROM Users
              WHERE LoginId = @LoginId AND UserId <> @UserId;",
            connection,
            transaction,
            new SqlParameter("@LoginId", loginId),
            new SqlParameter("@UserId", currentUserId));

        if (Convert.ToInt32(command.ExecuteScalar() ?? 0) > 0)
        {
            throw new BusinessException("Login ID already exists. Please choose another login ID.");
        }
    }
}
