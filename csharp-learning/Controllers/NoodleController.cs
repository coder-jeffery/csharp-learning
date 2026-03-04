using BookStore.Models;
using BookStore.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("Noodle")]
public class NoodleController : Controller
{
    
    private INoodleRepository _noodleRepository;

    public NoodleController(INoodleRepository noodleRepository)
    {
        _noodleRepository = noodleRepository;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var noodles = _noodleRepository.GetNoodles();

        var viewModels = new HomeViewModel()
        {
            Noodles = _noodleRepository.GetNoodles().ToList(),
            Feedbacks = new List<Feedback>()
        };
        
        return View(viewModels);
    }

    // [HttpGet]
    // public IActionResult Index()
    // {
    //     // var feedbacks  = _feedbackRepository.GetAllFeedbacks();
    //
    //     var viewModels = new HomeViewModel()
    //     {
    //         Feedbacks = _feedbackRepository.GetAllFeedbacks().ToList(),
    //         Noodles = _noodleRepository.GetNoodles().ToList()
    //     };
    //
    //     return View(viewModels);
    // }
}