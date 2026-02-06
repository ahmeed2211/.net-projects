using Microsoft.EntityFrameworkCore;
using TP4.Data;
using TP4.Models;

namespace TP4.Repositories
{
    public interface IMovieRepository
    {
        Task<List<Movie>> GetAllAsync();
        Task<Movie?> GetByIdAsync(int id);
        Task<Movie> CreateAsync(Movie movie);
        Task UpdateAsync(Movie movie);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<List<Movie>> GetMoviesbyGenreAsync(string Genre = "Action");
        Task<List<Movie>> GetMoviesOrderedByDateAsync();
        Task<List<Movie>> GetMoviesOrderedByNameAsync();
        Task<int> GetTotalStockAsync();
    }

    public class MovieRepository : IMovieRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public MovieRepository(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }

        public async Task<List<Movie>> GetAllAsync()
        {
            return await _context.Movies.ToListAsync();
        }

        public async Task<Movie?> GetByIdAsync(int id)
        {
            return await _context.Movies.FirstOrDefaultAsync(m => m.Id == id);
        }

        public async Task<Movie> CreateAsync(Movie movie)
        {
            _context.Movies.Add(movie);
            await _context.SaveChangesAsync();
            return movie;
        }

        public async Task UpdateAsync(Movie movie)
        {
            _context.Entry(movie).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var movie = await GetByIdAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Movies.AnyAsync(m => m.Id == id);
        }

        public async Task<string> UploadImageAsync(IFormFile photo)
        {
            if (photo == null) return null;

            var fileName = Guid.NewGuid().ToString() + Path.GetExtension(photo.FileName);
            var path = Path.Combine(_webHostEnvironment.WebRootPath, "images", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await photo.CopyToAsync(stream);
            }

            return fileName;
        }
        public async Task<List<Movie>> GetMoviesbyGenreAsync(string Genre = "Action")
        {
            return await _context.Movies
                .Include(m => m.Genre)
                .Where(m => m.Genre.GenreName == Genre)
                .ToListAsync();
        }
        public async Task<List<Movie>> GetMoviesOrderedByDateAsync()
        {
            return await _context.Movies
                .OrderBy(m => m.AdditionDate)
                .ToListAsync();

        }
        public async Task<List<Movie>> GetMoviesOrderedByNameAsync()
        {
            return await _context.Movies
                .OrderBy(m => m.Name)
                .ToListAsync();

        }
        public async Task<int> GetTotalStockAsync()
        {
            int allstock = 0;
            var movies = await _context.Movies.ToListAsync();
            foreach(var movie in movies)
            {
                allstock += (movie.Stock);
            }
            return allstock;

        }
       
    }
}