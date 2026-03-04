using BookStore.Models;
using BookStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("Home")]
public class HomeController : Controller
{
    
    private INoodleRepository _noodleRepository;
    private IFeedbackRepository _feedbackRepository;

    public HomeController(INoodleRepository noodleRepository, IFeedbackRepository feedbackRepository)
    {
        _noodleRepository = noodleRepository;
        _feedbackRepository = feedbackRepository;
    }

    
    [HttpGet]
    public IActionResult Index() // IActionResult
    {
        var viewModels = new HomeViewModel()
        {
            Feedbacks = _feedbackRepository.GetAllFeedbacks().ToList(),
            Noodles = _noodleRepository.GetNoodles().ToList()
        };
        return View(viewModels);
    }
}