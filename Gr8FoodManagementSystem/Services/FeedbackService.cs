using System.Data;
using Gr8FoodManagementSystem.Data;

namespace Gr8FoodManagementSystem.Services;

public class FeedbackService
{
    private readonly FeedbackRepository _feedbackRepository;

    public FeedbackService(FeedbackRepository feedbackRepository)
    {
        _feedbackRepository = feedbackRepository;
    }

    public DataTable GetFeedbackForManager() => _feedbackRepository.GetFeedbackForManager();

    public DataTable GetCompletedOrdersForFeedback(int customerUserId) => _feedbackRepository.GetCompletedOrdersForFeedback(customerUserId);

    public void SubmitFeedback(int orderId, int customerUserId, string comments) => _feedbackRepository.SubmitFeedback(orderId, customerUserId, comments);

    public void SaveManagerResponse(int feedbackId, int managerUserId, string responseText) => _feedbackRepository.SaveManagerResponse(feedbackId, managerUserId, responseText);
}
