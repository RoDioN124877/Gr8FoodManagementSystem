namespace Gr8FoodManagementSystem.Models;

public class Order
{
    public int OrderId { get; set; }
    public int CustomerUserId { get; set; }
    public int? AssignedChefUserId { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime LastUpdated { get; set; }
}
