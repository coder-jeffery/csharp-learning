namespace BookStore.Models;

public class MockFeedbackRepository : IFeedbackRepository
{
    
    private List<Feedback> _feedbacks;

    public MockFeedbackRepository()
    {
        if (_feedbacks == null)
        {
            InitializeFeedback();
        }
    }

    private void InitializeFeedback()
    {
        _feedbacks = new List<Feedback>
        {
            new Feedback {Id =1, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            new Feedback {Id =2, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            new Feedback {Id =3, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            new Feedback {Id =4, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            new Feedback {Id =5, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            new Feedback {Id =6, Name = "test", CreateDateUTC =  DateTime.UtcNow, Email = "xxx@qqq.com", Message = "this is message"},
            
        };
    }

    public IEnumerable<Feedback> GetAllFeedbacks()
    {
        return _feedbacks;
    }

    public Feedback AddFeedback(Feedback feedback)
    {
        throw new NotImplementedException();
    }
}