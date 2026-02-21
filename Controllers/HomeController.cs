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
    public IActionResult Form(int? id)
    {
        var viewModel = new MovieViewModel
        {   
            Categories = _context.Categories.ToList()
        };
        if (id.HasValue)
        {
            var movie = _context.Movies.Find(id.Value);
            viewModel.Movie = movie;
        }
        return View(viewModel);
    }

    
    [HttpPost]
    public IActionResult Form(MovieViewModel viewModel)
    {
        if (viewModel.Movie.MovieId == 0)
        {
            _context.Movies.Add(viewModel.Movie);
        }
        else
        {
            _context.Movies.Update(viewModel.Movie);
        }
        _context.SaveChanges();
        return RedirectToAction("Movies");
    }

    [HttpGet]
    public IActionResult Movies()
    {
        var viewModel = new MovieViewModel
        {
            MovieList = _context.Movies.ToList()
        };
        return View(viewModel);
    }
    
    [HttpPost]
    public IActionResult Movies(int id)
    {
        var movie = _context.Movies.Find(id); // Step 1: Try to find it
        if (movie != null)                     // Step 2: Verify it exists
        {
            _context.Movies.Remove(movie);     // Step 3: Delete only if it exists
            _context.SaveChanges();
        }

        var viewModel = new MovieViewModel
        {
            MovieList = _context.Movies.ToList()
        };
        return View(viewModel);
    }
    
}