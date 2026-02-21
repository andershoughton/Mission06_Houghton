using Microsoft.AspNetCore.Mvc;
using Mission06_Houghton.Models; 

namespace Mission06_Houghton.Controllers
{
    public class HomeController : Controller
    {
        private readonly MovieCollectionContext _context;

        public HomeController(MovieCollectionContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetToKnowJoel()
        {
            return View();
        }

        [HttpGet]
        public IActionResult EnterMovie()
        {
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult EnterMovie(Movie response)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(response);
                _context.SaveChanges();
                return View("Confirmation", response); 
            }

            ViewBag.Categories = _context.Categories.ToList(); // re-load for the dropdown
            return View(response);
        }
    }
}