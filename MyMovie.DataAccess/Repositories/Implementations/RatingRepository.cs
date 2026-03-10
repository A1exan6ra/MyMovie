using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для работы с оценками
    /// </summary>
    public class RatingRepository : Repository<UserRating>, IRatingRepository
    {
        public RatingRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<UserRating?> GetUserRatingAsync(int userId, int movieId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(r => r.UserId == userId && r.MovieId == movieId);
        }

        public async Task<IEnumerable<UserRating>> GetUserRatingsAsync(int userId)
        {
            return await _dbSet
                .Include(r => r.Movie)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserRating>> GetMovieRatingsAsync(int movieId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Where(r => r.MovieId == movieId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<double?> GetAverageRatingAsync(int movieId)
        {
            return await _dbSet
                .Where(r => r.MovieId == movieId)
                .AverageAsync(r => (double?)r.Rating);
        }

        public async Task<int> GetRatingsCountAsync(int movieId)
        {
            return await _dbSet
                .CountAsync(r => r.MovieId == movieId);
        }
    }
}