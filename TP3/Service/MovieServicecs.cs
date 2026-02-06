using TP3.Data;
using TP3.Models;
using Microsoft.EntityFrameworkCore;

namespace TP3.Service
{
    public class MovieService
    {
        private readonly ApplicationDbContext _db;

        public MovieService(ApplicationDbContext db)
        {
            _db = db;
        }

        public ICollection<Movie> GetMovies()
        {
            return _db.Movies
                      .Include(m => m.Genre)
                      .ToList();
        }

        public Movie? GetMovieById(int id)
        {
            return _db.Movies
                      .Include(m => m.Genre)
                      .FirstOrDefault(m => m.Id == id);
        }

        public void AddMovie(Movie movie)
        {
            _db.Movies.Add(movie);
        }

        public void UpdateMovie(Movie movie)
        {
            _db.Movies.Update(movie);
        }

        public void DeleteMovie(Movie movie)
        {
            _db.Movies.Remove(movie);
        }
    }
}
