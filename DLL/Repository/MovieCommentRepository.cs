
using DLL.Context;
using Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace DLL.Repository
{
    public class MovieCommentRepository(AppDbContext context) : IMovieCommentRepository
    {
        public async Task CreateAsync(MovieComment entity)
        {
            await context.MovieComments.AddAsync(entity);
        }

        public async Task DeleteAsync(MovieComment entity)
        {
            context.MovieComments.Remove(entity);
        }

        public async Task<IEnumerable<MovieComment>> GetAllAsync()
        {
            return await context.MovieComments.ToListAsync();
        }

        public async Task<MovieComment?> GetByIdAsync(int id)
        {
            return await context.MovieComments
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<MovieComment>> GetAllByMovieIdAsync(int movieId)
        {
            return await context.MovieComments
                .Where(c => c.MovieId == movieId)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();
        }

        public async Task<MovieComment?> GetByIdAndMovieIdAsync(int id, int movieId)
        {
            return await context.MovieComments
                .FirstOrDefaultAsync(c => c.Id == id && c.MovieId == movieId);
        }

        public async Task UpdateAsync(MovieComment entity, string userId)
        {
            var existingComment = await context.MovieComments
                .FirstOrDefaultAsync(c => c.Id == entity.Id);

            if (existingComment != null)
            {
                existingComment.AuthorName = entity.AuthorName;
                existingComment.Text = entity.Text;
            }
        }

        public async Task SaveChangesAsync()
        {
            await context.SaveChangesAsync();
        }
    }
}
