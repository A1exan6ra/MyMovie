using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для кэша TMDB API
    /// </summary>
    public interface ITmdbCacheRepository : IRepository<TmdbCache>
    {
        /// <summary>
        /// Получить кэшированный ответ
        /// </summary>
        Task<TmdbCache?> GetCachedResponseAsync(string endpoint, string? requestParams = null);

        /// <summary>
        /// Сохранить ответ в кэш
        /// </summary>
        Task<TmdbCache> SaveResponseAsync(string endpoint, string response, string? requestParams = null, int expireMinutes = 60);

        /// <summary>
        /// Удалить устаревший кэш
        /// </summary>
        Task CleanupExpiredCacheAsync();

        /// <summary>
        /// Проверить, существует ли свежий кэш
        /// </summary>
        Task<bool> HasFreshCacheAsync(string endpoint, string? requestParams = null, int maxAgeMinutes = 60);
    }
}