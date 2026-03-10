using Microsoft.Extensions.Caching.Memory;

namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы с кэшированием
    /// </summary>
    public static class CacheHelper
    {
        private static IMemoryCache _cache = new MemoryCache(new MemoryCacheOptions());

        /// <summary>
        /// Получить значение из кэша
        /// </summary>
        public static T? Get<T>(string key)
        {
            return _cache.TryGetValue(key, out T value) ? value : default;
        }

        /// <summary>
        /// Сохранить значение в кэш
        /// </summary>
        public static void Set<T>(string key, T value, TimeSpan expiration)
        {
            _cache.Set(key, value, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration
            });
        }

        /// <summary>
        /// Удалить значение из кэша
        /// </summary>
        public static void Remove(string key)
        {
            _cache.Remove(key);
        }

        /// <summary>
        /// Получить или создать значение в кэше
        /// </summary>
        public static T GetOrCreate<T>(string key, Func<T> factory, TimeSpan expiration)
        {
            if (_cache.TryGetValue(key, out T value))
                return value;

            value = factory();
            Set(key, value, expiration);
            return value;
        }

        /// <summary>
        /// Асинхронно получить или создать значение в кэше
        /// </summary>
        public static async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan expiration)
        {
            if (_cache.TryGetValue(key, out T value))
                return value;

            value = await factory();
            Set(key, value, expiration);
            return value;
        }

        /// <summary>
        /// Создать ключ кэша для фильмов
        /// </summary>
        public static string GetMovieCacheKey(int movieId)
        {
            return $"movie_{movieId}";
        }

        /// <summary>
        /// Создать ключ кэша для поиска
        /// </summary>
        public static string GetSearchCacheKey(string query, int page)
        {
            return $"search_{query}_{page}";
        }

        /// <summary>
        /// Создать ключ кэша для пользователя
        /// </summary>
        public static string GetUserCacheKey(int userId)
        {
            return $"user_{userId}";
        }

        /// <summary>
        /// Создать ключ кэша для плейлистов пользователя
        /// </summary>
        public static string GetUserPlaylistsCacheKey(int userId)
        {
            return $"user_{userId}_playlists";
        }
    }
}