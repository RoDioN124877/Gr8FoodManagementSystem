using System.Data;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodVerifier;

internal static class Program
{
    private static int Main()
    {
        try
        {
            DatabaseInitializer.InitializeDatabase();
            AppServices.Initialize();

            var admin = AppServices.AuthenticationService.Login("admin", "admin123");
            var manager = AppServices.AuthenticationService.Login("manager", "manager123");
            var chef = AppServices.AuthenticationService.Login("chef", "chef123");
            var customer = AppServices.AuthenticationService.Login("customer", "customer123");

            Require(admin.RoleName == ApplicationConstants.Roles.SystemAdmin, "Admin login role routing failed.");
            Require(manager.RoleName == ApplicationConstants.Roles.Manager, "Manager login role routing failed.");
            Require(chef.RoleName == ApplicationConstants.Roles.Chef, "Chef login role routing failed.");
            Require(customer.RoleName == ApplicationConstants.Roles.Customer, "Customer login role routing failed.");

            var createdUserId = VerifyUserCrud(admin.UserId);
            VerifyMenuCrud();
            VerifyWalletOrderFeedbackAndReports(manager.UserId, chef.UserId, customer.UserId);

            Console.WriteLine("Verification completed successfully.");
            Console.WriteLine($"Temporary user CRUD path exercised with user id {createdUserId}.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Verification failed: {exception.Message}");
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static int VerifyUserCrud(int adminUserId)
    {
        var customerRoleId = GetRoleId(ApplicationConstants.Roles.Customer);
        var uniqueSuffix = DateTime.Now.ToString("yyyyMMddHHmmss");
        var loginId = $"verifier_{uniqueSuffix}";

        var user = new User
        {
            LoginId = loginId,
            Password = "verify123",
            RoleId = customerRoleId,
            IsActive = true
        };

        var profile = new UserProfile
        {
            FullName = "Verifier User",
            Email = "verifier@gr8food.edu",
            Phone = "0999999999",
            Address = "Verification Address",
            WalletBalance = 50
        };

        AppServices.UserService.SaveUser(user, profile);

        var createdUserRow = AppServices.UserService
            .GetUsers()
            .AsEnumerable()
            .FirstOrDefault(row => string.Equals(row.Field<string>("LoginId"), loginId, StringComparison.OrdinalIgnoreCase));

        Require(createdUserRow != null, "User creation was not persisted.");

        var createdUserId = createdUserRow!.Field<int>("UserId");
        var details = AppServices.UserService.GetUserDetails(createdUserId);
        details.User.Password = "verify456";
        details.Profile.Phone = "0888888888";

        AppServices.UserService.SaveUser(details.User, details.Profile);

        var updatedDetails = AppServices.UserService.GetUserDetails(createdUserId);
        Require(updatedDetails.User.Password == "verify456", "User password update failed.");
        Require(updatedDetails.Profile.Phone == "0888888888", "User profile update failed.");

        AppServices.UserService.DeleteUser(createdUserId, adminUserId);
        var deletedUserExists = AppServices.UserService
            .GetUsers()
            .AsEnumerable()
            .Any(row => row.Field<int>("UserId") == createdUserId);

        Require(!deletedUserExists, "User delete failed.");
        return createdUserId;
    }

    private static void VerifyMenuCrud()
    {
        var breakfastCategoryId = GetCategoryId("Breakfast");
        var uniqueName = $"Verifier Menu {DateTime.Now:HHmmss}";

        var menuItem = new MenuItem
        {
            CategoryId = breakfastCategoryId,
            ItemName = uniqueName,
            Description = "Temporary verification menu item",
            Price = 8.5m,
            IsAvailable = true
        };

        AppServices.MenuService.SaveMenuItem(menuItem);

        var createdRow = AppServices.MenuService
            .GetMenuItems(true)
            .AsEnumerable()
            .FirstOrDefault(row => string.Equals(row.Field<string>("ItemName"), uniqueName, StringComparison.OrdinalIgnoreCase));

        Require(createdRow != null, "Menu item creation failed.");

        menuItem.MenuItemId = createdRow!.Field<int>("MenuItemId");
        menuItem.Price = 9.75m;
        menuItem.IsAvailable = false;

        AppServices.MenuService.SaveMenuItem(menuItem);

        var updatedRow = AppServices.MenuService
            .GetMenuItems(true)
            .AsEnumerable()
            .First(row => row.Field<int>("MenuItemId") == menuItem.MenuItemId);

        Require(updatedRow.Field<decimal>("Price") == 9.75m, "Menu price update failed.");
        Require(updatedRow.Field<bool>("IsAvailable") == false, "Menu availability update failed.");

        AppServices.MenuService.DeleteMenuItem(menuItem.MenuItemId);

        var deletedStillExists = AppServices.MenuService
            .GetMenuItems(true)
            .AsEnumerable()
            .Any(row => row.Field<int>("MenuItemId") == menuItem.MenuItemId);

        Require(!deletedStillExists, "Menu item delete failed.");
    }

    private static void VerifyWalletOrderFeedbackAndReports(int managerUserId, int chefUserId, int customerUserId)
    {
        var balanceBeforeTopUp = AppServices.WalletService.GetWalletBalance(customerUserId);
        var balanceAfterTopUp = AppServices.WalletService.TopUpWallet(customerUserId, 10m);
        Require(balanceAfterTopUp == balanceBeforeTopUp + 10m, "Wallet top-up failed.");

        var menuRow = AppServices.MenuService.GetMenuItems(false).AsEnumerable().First();
        var menuItemId = menuRow.Field<int>("MenuItemId");
        var menuPrice = menuRow.Field<decimal>("Price");

        var orderId = AppServices.OrderService.PlaceOrder(customerUserId, new[]
        {
            new CartItem
            {
                MenuItemId = menuItemId,
                ItemName = menuRow.Field<string>("ItemName") ?? string.Empty,
                CategoryName = menuRow.Field<string>("CategoryName") ?? string.Empty,
                Quantity = 1,
                UnitPrice = menuPrice
            }
        });

        var balanceAfterOrder = AppServices.OrderService.GetWalletBalance(customerUserId);
        Require(balanceAfterOrder == balanceAfterTopUp - menuPrice, "Wallet deduction after order failed.");

        AppServices.OrderService.UpdateOrderStatus(orderId, chefUserId, ApplicationConstants.OrderStatuses.InProgress);
        AppServices.OrderService.UpdateOrderStatus(orderId, chefUserId, ApplicationConstants.OrderStatuses.Completed);

        AppServices.FeedbackService.SubmitFeedback(orderId, customerUserId, "Verification feedback for completed order.");

        var feedbackRow = AppServices.FeedbackService
            .GetFeedbackForManager()
            .AsEnumerable()
            .FirstOrDefault(row => row.Field<int>("OrderId") == orderId);

        Require(feedbackRow != null, "Feedback submission failed.");
        var feedbackId = feedbackRow!.Field<int>("FeedbackId");
        AppServices.FeedbackService.SaveManagerResponse(feedbackId, managerUserId, "Verification manager response.");

        var walletBeforeCancelFlow = AppServices.OrderService.GetWalletBalance(customerUserId);
        var cancelOrderId = AppServices.OrderService.PlaceOrder(customerUserId, new[]
        {
            new CartItem
            {
                MenuItemId = menuItemId,
                ItemName = menuRow.Field<string>("ItemName") ?? string.Empty,
                CategoryName = menuRow.Field<string>("CategoryName") ?? string.Empty,
                Quantity = 1,
                UnitPrice = menuPrice
            }
        });

        AppServices.OrderService.CancelOrder(cancelOrderId, customerUserId);
        var walletAfterCancelFlow = AppServices.OrderService.GetWalletBalance(customerUserId);
        Require(walletAfterCancelFlow == walletBeforeCancelFlow, "Wallet refund after cancellation failed.");

        var salesRows = AppServices.ReportService.GetSalesReport(0, 0, 0, 0);
        var walletRows = AppServices.ReportService.GetWalletReport(customerUserId, 0, 0);

        Require(salesRows.Rows.Count > 0, "Sales report returned no rows.");
        Require(walletRows.Rows.Count > 0, "Wallet report returned no rows.");
    }

    private static int GetRoleId(string roleName)
    {
        return AppServices.UserService
            .GetRoles()
            .AsEnumerable()
            .First(row => string.Equals(row.Field<string>("RoleName"), roleName, StringComparison.OrdinalIgnoreCase))
            .Field<int>("RoleId");
    }

    private static int GetCategoryId(string categoryName)
    {
        return AppServices.MenuService
            .GetCategories()
            .AsEnumerable()
            .First(row => string.Equals(row.Field<string>("CategoryName"), categoryName, StringComparison.OrdinalIgnoreCase))
            .Field<int>("CategoryId");
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }
}
