using Microsoft.AspNetCore.Mvc;
using TP1FirstApp.Models;

namespace TP1FirstApp.Controllers
{
    public class MovieController : Controller
    { 
        public IActionResult Index()
        {
            var movie = new Movie
            {
                Id = 1,
                Name = "First Movie"
            };
            var movies = new List<Movie>()
            {
                new Movie { Id = 2, Name = "The Conjuring" },
                new Movie { Id = 3, Name = "Ocean's 11" },
                new Movie { Id = 4, Name = "dsfhg" }, };
            movies.Add(movie);
            return View(movies);
        }
        public IActionResult Details(int id)
        {
            var movie = new Movie
            {
                Id = 1,
                Name = "First Movie"
            };
            var movies = new List<Movie>()
            {
                new Movie { Id = 2, Name = "The Conjuring" },
                new Movie { Id = 3, Name = "Ocean's 11" },
                new Movie { Id = 4, Name = "dsfhg" }, };
            movies.Add(movie);
            var resultmovie = movies.SingleOrDefault(m => m.Id == id);


            return View(resultmovie);
        }
    }
}
