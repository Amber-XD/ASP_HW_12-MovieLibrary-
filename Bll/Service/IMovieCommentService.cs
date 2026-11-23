    using Bll.DTO;
using Domain.Models;

namespace Bll.Service
{
    public interface IMovieCommentService
    {
        Task<List<MovieCommentDto>> GetCommentsByMovieIdAsync(int movieId);
        Task<MovieCommentDto?> GetCommentByIdAsync(int id, int movieId);
        Task AddCommentAsync(MovieComment comment);
        Task UpdateCommentAsync(MovieComment comment, int movieId);
        Task DeleteCommentAsync(int id, int movieId);
    }
}
