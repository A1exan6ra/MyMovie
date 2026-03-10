using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;
using System.Text.Json;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для кэша TMDB API
    /// </summary>
    public class TmdbCacheRepository : Repository<TmdbCache>, ITmdbCacheRepository
    {
        public TmdbCacheRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<TmdbCache?> GetCachedResponseAsync(string endpoint, string? requestParams = null)
        {
            var now = DateTime.UtcNow;

            return await _dbSet
                .Where(c => c.Endpoint == endpoint &&
                           c.RequestParams == requestParams &&
                           c.ExpiresAt > now)
                .OrderByDescending(c => c.CachedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<TmdbCache> SaveResponseAsync(string endpoint, string response, string? requestParams = null, int expireMinutes = 60)
        {
            var existing = await _dbSet
                .Where(c => c.Endpoint == endpoint && c.RequestParams == requestParams)
                .FirstOrDefaultAsync();

            var cache = new TmdbCache
            {
                Endpoint = endpoint,
                RequestParams = requestParams,
                ResponseData = response,
                CachedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes)
            };

            if (existing != null)
            {
                existing.ResponseData = response;
                existing.CachedAt = DateTime.UtcNow;
                existing.ExpiresAt = DateTime.UtcNow.AddMinutes(expireMinutes);
                await UpdateAsync(existing);
                return existing;
            }

            return await AddAsync(cache);
        }

        public async Task CleanupExpiredCacheAsync()
        {
            var expired = await _dbSet
                .Where(c => c.ExpiresAt <= DateTime.UtcNow)
                .ToListAsync();

            if (expired.Any())
            {
                _dbSet.RemoveRange(expired);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<bool> HasFreshCacheAsync(string endpoint, string? requestParams = null, int maxAgeMinutes = 60)
        {
            var now = DateTime.UtcNow;
            var cutoff = now.AddMinutes(-maxAgeMinutes);

            return await _dbSet
                .AnyAsync(c => c.Endpoint == endpoint &&
                              c.RequestParams == requestParams &&
                              c.CachedAt >= cutoff &&
                              c.ExpiresAt > now);
        }
    }
}