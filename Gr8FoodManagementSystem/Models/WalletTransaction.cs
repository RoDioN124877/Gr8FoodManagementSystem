namespace Gr8FoodManagementSystem.Models;

public class WalletTransaction
{
    public int WalletTransactionId { get; set; }
    public int CustomerUserId { get; set; }
    public string TransactionType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public decimal BalanceAfter { get; set; }
    public int? ReferenceOrderId { get; set; }
    public string Notes { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; }
}
