namespace Gr8FoodManagementSystem.Models;

public class FeedbackResponse
{
    public int FeedbackResponseId { get; set; }
    public int FeedbackId { get; set; }
    public int ManagerUserId { get; set; }
    public string ResponseText { get; set; } = string.Empty;
    public DateTime ResponseDate { get; set; }
}
