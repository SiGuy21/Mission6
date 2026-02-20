using Microsoft.AspNetCore.Mvc;
using Mission6_Jeppson.Models;

namespace Mission6_Jeppson.Controllers
{
    /// <summary>
    /// Main controller for the Joel Hilton Film Collection app.
    /// Handles home page, movie list, add, edit, and delete operations.
    /// </summary>
    public class HomeController : Controller
    {
        private readonly MovieContext _context;

        public HomeController(MovieContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Displays the full list of movies in the collection.
        /// </summary>
        [HttpGet]
        public IActionResult MovieList()
        {
            var movies = _context.Movies
                .OrderBy(m => m.Title)
                .ToList();
            return View(movies);
        }

        /// <summary>
        /// Displays the form to add a new movie.
        /// </summary>
        [HttpGet]
        public IActionResult AddMovie()
        {
            return View();
        }

        /// <summary>
        /// Saves a new movie to the collection.
        /// Validates required fields: Title, Year, Edited, CopiedToPlex.
        /// Year must be 1888 or later.
        /// </summary>
        [HttpPost]
        public IActionResult AddMovie(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Add(movie);
                _context.SaveChanges();
                TempData["SuccessMessage"] = $"\"{movie.Title}\" was added to the collection.";
                return RedirectToAction("MovieList");
            }
            return View(movie);
        }

        /// <summary>
        /// Displays the form to edit an existing movie.
        /// </summary>
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        /// <summary>
        /// Updates an existing movie in the collection.
        /// </summary>
        [HttpPost]
        public IActionResult Edit(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Movies.Update(movie);
                _context.SaveChanges();
                TempData["SuccessMessage"] = $"\"{movie.Title}\" was updated.";
                return RedirectToAction("MovieList");
            }
            return View(movie);
        }

        /// <summary>
        /// Displays confirmation page before deleting a movie.
        /// </summary>
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            return View(movie);
        }

        /// <summary>
        /// Deletes a movie from the collection.
        /// </summary>
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            var title = movie.Title;
            _context.Movies.Remove(movie);
            _context.SaveChanges();
            TempData["SuccessMessage"] = $"\"{title}\" was removed from the collection.";
            return RedirectToAction("MovieList");
        }

        public IActionResult GetToKnow()
        {
            return View();
        }
    }
}
