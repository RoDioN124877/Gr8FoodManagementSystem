namespace Gr8FoodManagementSystem.Models;

public class Feedback
{
    public int FeedbackId { get; set; }
    public int OrderId { get; set; }
    public int CustomerUserId { get; set; }
    public string Comments { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
