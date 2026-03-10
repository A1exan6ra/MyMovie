using Microsoft.Extensions.Caching.Memory;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.Services.ExternalApi
{
    /// <summary>
    /// Сервис кэширования для API запросов
    /// </summary>
    public class ApiCacheService
    {
        private readonly IMemoryCache _cache;
        private readonly ITmdbCacheRepository _cacheRepository;

        public ApiCacheService(IMemoryCache cache, ITmdbCacheRepository cacheRepository)
        {
            _cache = cache;
            _cacheRepository = cacheRepository;
        }

        /// <summary>
        /// Получить данные из кэша или выполнить запрос
        /// </summary>
        public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration)
        {
            // Пробуем получить из memory cache
            if (_cache.TryGetValue(key, out T cachedValue))
                return cachedValue;

            // Пробуем получить из БД (persistent cache)
            var dbCache = await _cacheRepository.GetCachedResponseAsync(key);
            if (dbCache != null)
            {
                try
                {
                    var value = System.Text.Json.JsonSerializer.Deserialize<T>(dbCache.ResponseData);
                    if (value != null)
                    {
                        _cache.Set(key, value, expiration);
                        return value;
                    }
                }
                catch { }
            }

            // Выполняем запрос
            var result = await factory();

            // Сохраняем в memory cache
            _cache.Set(key, result, expiration);

            // Сохраняем в БД
            try
            {
                var json = System.Text.Json.JsonSerializer.Serialize(result);
                await _cacheRepository.SaveResponseAsync(key, json, null, (int)expiration.TotalMinutes);
            }
            catch { }

            return result;
        }

        /// <summary>
        /// Очистить устаревший кэш
        /// </summary>
        public async Task CleanupAsync()
        {
            await _cacheRepository.CleanupExpiredCacheAsync();
        }

        /// <summary>
        /// Удалить конкретный ключ из кэша
        /// </summary>
        public void Remove(string key)
        {
            _cache.Remove(key);
        }
    }
}