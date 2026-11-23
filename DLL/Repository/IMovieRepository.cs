using DLL.Queries;
using Domain.Models;

namespace DLL.Repository
{
    public interface IMovieRepository : IRepository<Movie>
    {
        Task DeleteByIdAndUserIdAsync(int id, string userId);

        Task<IEnumerable<Movie>> GetAllByUserIdAsync(string userId);

        Task<Movie?> GetByIdAndUserIdAsync(int id, string userId);

        List<Movie> SearchByFilter(MovieFilter movieFilter);
    }
}
