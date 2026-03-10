using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для работы с историей просмотров
    /// </summary>
    public class WatchHistoryRepository : Repository<WatchHistory>, IWatchHistoryRepository
    {
        public WatchHistoryRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<WatchHistory>> GetUserHistoryAsync(int userId, int limit = 50)
        {
            return await _dbSet
                .Include(wh => wh.Movie)
                .Where(wh => wh.UserId == userId)
                .OrderByDescending(wh => wh.WatchedAt)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<IEnumerable<WatchHistory>> GetTodayHistoryAsync(int userId)
        {
            var today = DateTime.UtcNow.Date;
            return await _dbSet
                .Include(wh => wh.Movie)
                .Where(wh => wh.UserId == userId && wh.WatchedAt.Date == today)
                .OrderByDescending(wh => wh.WatchedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<WatchHistory>> GetYesterdayHistoryAsync(int userId)
        {
            var yesterday = DateTime.UtcNow.Date.AddDays(-1);
            return await _dbSet
                .Include(wh => wh.Movie)
                .Where(wh => wh.UserId == userId && wh.WatchedAt.Date == yesterday)
                .OrderByDescending(wh => wh.WatchedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<WatchHistory>> GetThisWeekHistoryAsync(int userId)
        {
            var weekAgo = DateTime.UtcNow.Date.AddDays(-7);
            return await _dbSet
                .Include(wh => wh.Movie)
                .Where(wh => wh.UserId == userId && wh.WatchedAt.Date >= weekAgo)
                .OrderByDescending(wh => wh.WatchedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<WatchHistory>> GetHistoryByDateAsync(int userId, DateTime date)
        {
            return await _dbSet
                .Include(wh => wh.Movie)
                .Where(wh => wh.UserId == userId && wh.WatchedAt.Date == date.Date)
                .OrderByDescending(wh => wh.WatchedAt)
                .ToListAsync();
        }

        public async Task<WatchHistory?> GetLastWatchAsync(int userId, int movieId)
        {
            return await _dbSet
                .Where(wh => wh.UserId == userId && wh.MovieId == movieId)
                .OrderByDescending(wh => wh.WatchedAt)
                .FirstOrDefaultAsync();
        }

        public async Task ClearUserHistoryAsync(int userId)
        {
            var history = await _dbSet.Where(wh => wh.UserId == userId).ToListAsync();
            _dbSet.RemoveRange(history);
            await _context.SaveChangesAsync();
        }

        public async Task<Dictionary<DateTime, int>> GetWatchStatisticsAsync(int userId, int days = 30)
        {
            var startDate = DateTime.UtcNow.Date.AddDays(-days);

            var stats = await _dbSet
                .Where(wh => wh.UserId == userId && wh.WatchedAt.Date >= startDate)
                .GroupBy(wh => wh.WatchedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Date, x => x.Count);

            return stats;
        }
    }
}