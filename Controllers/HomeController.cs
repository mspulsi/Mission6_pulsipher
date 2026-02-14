using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6_pulsipher.Models;

namespace Mission6_pulsipher.Controllers;

public class HomeController : Controller
{
    private MovieContext _context;
    
    public HomeController(MovieContext temp)
    {
        _context = temp;
    }
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Joel()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Form()
    {
        return View();
    }
    
    [HttpPost]
    public IActionResult Form(Movie response)
    {
        _context.Movies.Add(response);
        _context.SaveChanges();
        return View("Index");
    }
}