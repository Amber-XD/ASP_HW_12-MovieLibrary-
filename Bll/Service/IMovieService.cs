using Bll.DTO;
using Domain.Models;

namespace Bll.Service
{
    public interface IMovieService
    {
        Task<List<MovieDto>> GetAllMoviesAsync();

        Task<MovieDto?> GetMovieByIdAsync(int id);

        Task<List<MovieDto>> GetAllMoviesByUserIdAsync(string userId);

        Task<MovieDto?> GetMovieByIdAndUserIdAsync(int id, string userId);

        Task AddMovieAsync(Movie movie);

        Task UpdateMovieAsync(Movie movie, string userId);

        Task DeleteMovieAsync(int id, string userId);

        Task<List<MovieDto>> SearchMoviesAsync(
            MovieSearchField field,
            string value,
            string userId);
    }
}
