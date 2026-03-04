using BookStore.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("Feedback")]
public class FeedbackController : Controller
{
    
    private IFeedbackRepository _feedbackRepository;

    public FeedbackController(IFeedbackRepository repository)
    {
        _feedbackRepository = repository;
    }

    // GET
    [HttpPost]
    public IActionResult Index(Feedback feedback)
    {
        if (ModelState.IsValid)
        {
            _feedbackRepository.AddFeedback(feedback);
            return RedirectToAction("FeedbackComplete");
        }

        return View();
    }

    [HttpGet]
    public IActionResult FeedbackComplete()
    {
        return View();
    }
}