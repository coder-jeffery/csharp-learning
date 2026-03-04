namespace BookStore.Models;

public interface IFeedbackRepository
{
    IEnumerable<Feedback> GetAllFeedbacks();
    Feedback AddFeedback(Feedback feedback);


}