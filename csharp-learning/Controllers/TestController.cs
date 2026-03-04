using System.Data;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.controller;

[ApiController]
[Route("Test")]
/**
 *第一种方式： [Controller]
 *第二种方式：继承 Controller
 *第三种方式  TestController
 * 
 */
public class TestController: Controller
{

    [HttpGet]
    public String Index()
    {
        return "hello, TestController";
    }
    
    [HttpGet]
    [Route("/Test/Contact")]
    public ActionResult Contact()
    {
        return View();
    }
}