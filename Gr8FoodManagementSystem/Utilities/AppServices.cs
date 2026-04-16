using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Services;

namespace Gr8FoodManagementSystem.Utilities;

public static class AppServices
{
    public static AuthenticationService AuthenticationService { get; private set; } = null!;
    public static UserService UserService { get; private set; } = null!;
    public static MenuService MenuService { get; private set; } = null!;
    public static WalletService WalletService { get; private set; } = null!;
    public static OrderService OrderService { get; private set; } = null!;
    public static FeedbackService FeedbackService { get; private set; } = null!;
    public static ReportService ReportService { get; private set; } = null!;

    public static void Initialize()
    {
        var databaseHelper = new DatabaseHelper(DatabaseConfiguration.GetApplicationConnectionString());
        var userRepository = new UserRepository(databaseHelper);
        var categoryRepository = new CategoryRepository(databaseHelper);
        var menuRepository = new MenuRepository(databaseHelper);
        var walletRepository = new WalletRepository(databaseHelper);
        var orderRepository = new OrderRepository(databaseHelper);
        var feedbackRepository = new FeedbackRepository(databaseHelper);
        var reportRepository = new ReportRepository(databaseHelper);

        AuthenticationService = new AuthenticationService(userRepository);
        UserService = new UserService(userRepository);
        MenuService = new MenuService(menuRepository, categoryRepository);
        WalletService = new WalletService(walletRepository);
        OrderService = new OrderService(orderRepository, walletRepository);
        FeedbackService = new FeedbackService(feedbackRepository);
        ReportService = new ReportService(reportRepository, userRepository, categoryRepository);
    }
}
