
using Domain.Models;

namespace DLL.Repository
{
    public interface IMovieCommentRepository : IRepository<MovieComment>
    {
        Task<IEnumerable<MovieComment>> GetAllByMovieIdAsync(int movieId);
        Task<MovieComment?> GetByIdAndMovieIdAsync(int id, int movieId);
    }
}
