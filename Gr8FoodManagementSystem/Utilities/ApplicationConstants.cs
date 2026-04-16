namespace Gr8FoodManagementSystem.Utilities;

public static class ApplicationConstants
{
    public static class Roles
    {
        public const string SystemAdmin = "System Admin";
        public const string Manager = "Manager";
        public const string Chef = "Chef";
        public const string Customer = "Customer";
    }

    public static class OrderStatuses
    {
        public const string Pending = "Pending";
        public const string InProgress = "In Progress";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";
    }

    public static class WalletTransactionTypes
    {
        public const string TopUp = "TopUp";
        public const string Payment = "Payment";
        public const string Refund = "Refund";
    }
}
