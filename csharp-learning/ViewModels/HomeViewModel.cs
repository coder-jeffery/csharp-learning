using BookStore.Models;

namespace BookStore.ViewModels;



public class HomeViewModel
{
    public IList<Noodle> Noodles { get; set; }
    public IList<Feedback> Feedbacks { get; set; }
    
}