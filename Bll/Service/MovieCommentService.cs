using AutoMapper;
using Bll.DTO;
using DLL.Repository;
using Domain.Models;

namespace Bll.Service
{
    public class MovieCommentService(
        IMovieCommentRepository _commentRepository,
        IMovieRepository _movieRepository,
        IMapper _mapper) : IMovieCommentService
    {
        public async Task<List<MovieCommentDto>> GetCommentsByMovieIdAsync(int movieId)
        {
            var movie = await _movieRepository.GetByIdAsync(movieId);

            if (movie == null)
                throw new KeyNotFoundException("Movie not found.");

            var comments = await _commentRepository.GetAllByMovieIdAsync(movieId);

            return _mapper.Map<List<MovieCommentDto>>(comments);
        }

        public async Task<MovieCommentDto?> GetCommentByIdAsync(int id, int movieId)
        {
            var comment = await _commentRepository.GetByIdAndMovieIdAsync(id, movieId);

            return _mapper.Map<MovieCommentDto?>(comment);
        }

        public async Task AddCommentAsync(MovieComment comment)
        {
            var movie = await _movieRepository.GetByIdAsync(comment.MovieId);

            if (movie == null)
                throw new KeyNotFoundException("Movie not found.");

            comment.Id = 0;
            comment.CreatedAt = DateTime.UtcNow;

            await _commentRepository.CreateAsync(comment);
            await _commentRepository.SaveChangesAsync();
        }

        public async Task UpdateCommentAsync(MovieComment comment, int movieId)
        {
            var existingComment = await _commentRepository
                .GetByIdAndMovieIdAsync(comment.Id, movieId);

            if (existingComment == null)
                throw new KeyNotFoundException("Comment not found.");

            existingComment.AuthorName = comment.AuthorName;
            existingComment.Text = comment.Text;

            await _commentRepository.SaveChangesAsync();
        }

        public async Task DeleteCommentAsync(int id, int movieId)
        {
            var comment = await _commentRepository.GetByIdAndMovieIdAsync(id, movieId);

            if (comment == null)
                throw new KeyNotFoundException("Comment not found.");

            await _commentRepository.DeleteAsync(comment);
            await _commentRepository.SaveChangesAsync();
        }
    }
}
