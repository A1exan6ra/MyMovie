using Microsoft.Extensions.Configuration;

namespace MyMovie.Services.ExternalApi
{
    /// <summary>
    /// Фабрика для создания TMDB API клиентов
    /// </summary>
    public class TmdbApiClientFactory
    {
        private readonly IConfiguration _configuration;
        private readonly ApiCacheService _cacheService;
        private readonly ApiRateLimiter _rateLimiter;

        public TmdbApiClientFactory(
            IConfiguration configuration,
            ApiCacheService cacheService,
            ApiRateLimiter rateLimiter)
        {
            _configuration = configuration;
            _cacheService = cacheService;
            _rateLimiter = rateLimiter;
        }

        public ITmdbApiClient CreateClient()
        {
            return new TmdbApiClient(_configuration, _cacheService, _rateLimiter);
        }

        public ITmdbApiClient CreateClientWithCustomLanguage(string language)
        {
            // Можно создать клиент с другим языком
            return new TmdbApiClient(_configuration, _cacheService, _rateLimiter);
        }
    }
}