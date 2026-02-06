using TP4.Services.ServiceContracts;
using TP4.Repositories;
using TP4.Models;

namespace TP4.Services.Services
{
    public class MovieService : IMovieService
    {
        private readonly MovieRepository _movieRepository;
        public MovieService(MovieRepository movieRepository)
        {
            _movieRepository = movieRepository;
        }


        public async Task<List<Movie>> GetAllMoviesAsync()
        {
            return await _movieRepository.GetAllAsync();
        }

        public async Task<Movie?> GetMovieByIdAsync(int id)
        {
            return await _movieRepository.GetByIdAsync(id);
        }

        public async Task<Movie> CreateMovieAsync(Movie movie, IFormFile photo = null)
        {
            if (photo != null)
            {
                var imageFileName = await _movieRepository.UploadImageAsync(photo);
                movie.ImageFile = imageFileName;
            }

            return await _movieRepository.CreateAsync(movie);
        }

        public async Task UpdateMovieAsync(Movie movie)
        {
            await _movieRepository.UpdateAsync(movie);
        }

        public async Task DeleteMovieAsync(int id)
        {
            await _movieRepository.DeleteAsync(id);
        }
        public async Task<List<Movie>> GetMoviesbyGenreAsync(string Genre = "Action")
        {
            return await _movieRepository.GetMoviesbyGenreAsync(Genre);
        }
        public async Task<List<Movie>> GetMoviesOrderedByDateAsync()
        {
            return await _movieRepository.GetMoviesOrderedByDateAsync();
        }

        public async Task<List<Movie>> GetMoviesOrderedByNameAsync()
        {
            return await _movieRepository.GetMoviesOrderedByNameAsync();
        }

        public async Task<int> GetTotalStockAsync()
        {
            return await _movieRepository.GetTotalStockAsync();
        }
    }
}
