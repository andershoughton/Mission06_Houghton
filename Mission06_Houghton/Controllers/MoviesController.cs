using Microsoft.AspNetCore.Mvc;
using Mission06_Houghton.Models;

namespace Mission06_Houghton.Controllers;

public class MoviesController : Controller
{
    private readonly MovieCollectionContext _context;

    public MoviesController(MovieCollectionContext temp)
    {
        _context = temp;
    }

    // LIST
    public IActionResult Index()
    {
        var movies = _context.Movies.ToList();
        return View(movies);
    }

    // EDIT (GET)
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var movie = _context.Movies.SingleOrDefault(x => x.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }
        ViewBag.Categories = _context.Categories.ToList();
        return View(movie);
    }

    // EDIT (POST)
    [HttpPost]
    public IActionResult Edit(Movie updatedMovie)
    {
        if (ModelState.IsValid)
        {
            _context.Update(updatedMovie);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        ViewBag.Categories = _context.Categories.ToList();
        return View(updatedMovie);
    }

    // DELETE (GET)
    [HttpGet]
    public IActionResult Delete(int id)
    {
        var movie = _context.Movies.SingleOrDefault(x => x.MovieId == id);

        if (movie == null)
        {
            return NotFound();
        }

        return View(movie);
    }

    // DELETE (POST)
    [HttpPost]
    public IActionResult DeleteConfirmed(int movieId)
    {
        var movie = _context.Movies.SingleOrDefault(x => x.MovieId == movieId);

        if (movie != null)
        {
            _context.Movies.Remove(movie);
            _context.SaveChanges();
        }

        return RedirectToAction("Index");
    }
}