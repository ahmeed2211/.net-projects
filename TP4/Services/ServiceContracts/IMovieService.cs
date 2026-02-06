using TP4.Models;

namespace TP4.Services.ServiceContracts
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllMoviesAsync();
        Task<Movie?> GetMovieByIdAsync(int id);
        Task<Movie> CreateMovieAsync(Movie movie, IFormFile photo = null);
        Task UpdateMovieAsync(Movie movie);
        Task DeleteMovieAsync(int id);
        public Task<List<Movie>> GetMoviesbyGenreAsync(string Genre = "Action");
        Task<List<Movie>> GetMoviesOrderedByDateAsync();
        Task<List<Movie>> GetMoviesOrderedByNameAsync();
        Task<int> GetTotalStockAsync();
    }
}
