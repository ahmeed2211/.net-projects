using Microsoft.AspNetCore.Mvc;
using TP4.Models;
using TP4.Services;
using TP4.Services.ServiceContracts;

namespace TP4.Controllers
{
    public class MoviesController : Controller
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        // GET: Movies

        public async Task<IActionResult> Index(string sortBy = "", string genre = "")
        {
            List<Movie> movies;
            switch (sortBy?.ToLower())
            {
                case "date":
                    movies = await _movieService.GetMoviesOrderedByDateAsync();
                    ViewBag.SortBy = "date";
                    break;
                case "name":
                    movies = await _movieService.GetMoviesOrderedByNameAsync();
                    ViewBag.SortBy = "name";
                    break;
                default:
                    movies = await _movieService.GetAllMoviesAsync();
                    ViewBag.SortBy = "";
                    break;
            }
            if (!string.IsNullOrEmpty(genre))
            {
                movies = await _movieService.GetMoviesbyGenreAsync(genre);
                ViewBag.SelectedGenre = genre;
            }

            ViewBag.TotalStock = await _movieService.GetTotalStockAsync();

            return View(movies);
        }

        // GET: Movies/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // GET: Movies/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Movies/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MovieVM model, IFormFile photo)
        {
            if (!ModelState.IsValid) return View(model);

            try
            {
                await _movieService.CreateMovieAsync(model.movie, photo);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception)
            {
                throw;
            }
        }

        // GET: Movies/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Movies/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,ImageFile,AdditionDate,Stock")] Movie movie)
        {
            if (id != movie.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    await _movieService.UpdateMovieAsync(movie);
                }
                catch (Exception)
                {
                    if (!await MovieExists(movie.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(movie);
        }

        // GET: Movies/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var movie = await _movieService.GetMovieByIdAsync(id.Value);
            if (movie == null) return NotFound();

            return View(movie);
        }

        // POST: Movies/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _movieService.DeleteMovieAsync(id);
            return RedirectToAction(nameof(Index));
        }

        private async Task<bool> MovieExists(int id)
        {
            return await _movieService.GetMovieByIdAsync(id) != null;
        }
        // Add this action method
        public async Task<IActionResult> ByGenre(string genre = "Action")
        {
            var movies = await _movieService.GetMoviesbyGenreAsync(genre);
            ViewBag.SelectedGenre = genre;
            return View(movies);
        }
    }
}