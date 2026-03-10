using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для "Продолжить просмотр"
    /// </summary>
    public class ContinueWatchingRepository : Repository<ContinueWatching>, IContinueWatchingRepository
    {
        public ContinueWatchingRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<ContinueWatching>> GetUserContinueWatchingAsync(int userId, int limit = 10)
        {
            return await _dbSet
                .Include(cw => cw.Movie)
                .Where(cw => cw.UserId == userId)
                .OrderByDescending(cw => cw.LastWatched)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<ContinueWatching?> GetItemAsync(int userId, int movieId, int? seasonNumber = null, int? episodeNumber = null)
        {
            var query = _dbSet.Where(cw => cw.UserId == userId && cw.MovieId == movieId);

            if (seasonNumber.HasValue)
                query = query.Where(cw => cw.SeasonNumber == seasonNumber);

            if (episodeNumber.HasValue)
                query = query.Where(cw => cw.EpisodeNumber == episodeNumber);

            return await query.FirstOrDefaultAsync();
        }

        public async Task<ContinueWatching> AddOrUpdateAsync(ContinueWatching item)
        {
            var existing = await GetItemAsync(item.UserId, item.MovieId, item.SeasonNumber, item.EpisodeNumber);

            if (existing != null)
            {
                existing.ProgressSeconds = item.ProgressSeconds;
                existing.ProgressPercentage = item.ProgressPercentage;
                existing.LastWatched = DateTime.UtcNow;
                existing.EpisodeTitle = item.EpisodeTitle ?? existing.EpisodeTitle;

                await UpdateAsync(existing);
                return existing;
            }

            return await AddAsync(item);
        }

        public async Task RemoveAsync(int userId, int movieId, int? seasonNumber = null, int? episodeNumber = null)
        {
            var item = await GetItemAsync(userId, movieId, seasonNumber, episodeNumber);
            if (item != null)
            {
                await DeleteAsync(item);
            }
        }

        public async Task ClearUserContinueWatchingAsync(int userId)
        {
            var items = await _dbSet.Where(cw => cw.UserId == userId).ToListAsync();
            _dbSet.RemoveRange(items);
            await _context.SaveChangesAsync();
        }
    }
}