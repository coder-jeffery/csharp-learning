using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("Demo")]
public class DemoController : Controller
{
    // GET
    [HttpGet]
    // [Route("Demo/Index")]
    public IActionResult Index()
    {
        return View();
    }
}