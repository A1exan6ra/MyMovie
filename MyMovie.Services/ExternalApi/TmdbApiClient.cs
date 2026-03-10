using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using MyMovie.Common.DTOs;
using MyMovie.Services.ExternalApi.Mappings;
using MyMovie.Services.ExternalApi.Models;
using MyMovie.Services.Helpers;

namespace MyMovie.Services.ExternalApi
{
    /// <summary>
    /// Клиент для работы с TMDB API
    /// </summary>
    public class TmdbApiClient : ITmdbApiClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly string _language;
        private readonly ApiCacheService _cacheService;
        private readonly ApiRateLimiter _rateLimiter;

        public TmdbApiClient(IConfiguration configuration, ApiCacheService cacheService, ApiRateLimiter rateLimiter)
        {
            _apiKey = configuration["ApiKeys:Tmdb"]
                ?? throw new InvalidOperationException("TMDB API key not found");

            _baseUrl = configuration["ApiSettings:TmdbBaseUrl"] ?? "https://api.themoviedb.org/3";
            _language = configuration["ApiSettings:TmdbLanguage"] ?? "ru-RU";

            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _apiKey);

            _cacheService = cacheService;
            _rateLimiter = rateLimiter;
        }

        public async Task<List<MovieDto>> SearchMoviesAsync(string query, int page = 1)
        {
            var cacheKey = $"search_{query}_{page}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/search/movie?query={Uri.EscapeDataString(query)}&page={page}&language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbSearchResponse>(url);

                return response?.ToMovieDtoList() ?? new();
            }, TimeSpan.FromHours(1));
        }

        public async Task<MovieDto?> GetMovieDetailsAsync(int tmdbId)
        {
            var cacheKey = $"movie_{tmdbId}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/{tmdbId}?language={_language}&append_to_response=credits,videos";
                var response = await _httpClient.GetFromJsonAsync<TmdbMovieResponse>(url);

                if (response == null) return null;

                var movieDto = response.ToMovieDto();

                // Получаем дополнительную информацию
                var credits = await GetMovieCreditsAsync(tmdbId);
                if (credits != null)
                {
                    movieDto.Actors = credits.GetActors()?.Split(',').Select(a => a.Trim()).ToList();
                    movieDto.Director = credits.GetDirector();
                }

                movieDto.TrailerUrl = await GetMovieTrailerAsync(tmdbId);

                return movieDto;
            }, TimeSpan.FromDays(1));
        }

        public async Task<List<MovieDto>> GetPopularMoviesAsync(int page = 1)
        {
            var cacheKey = $"popular_{page}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/popular?page={page}&language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbSearchResponse>(url);

                return response?.ToMovieDtoList() ?? new();
            }, TimeSpan.FromHours(6));
        }

        public async Task<List<MovieDto>> GetTopRatedMoviesAsync(int page = 1)
        {
            var cacheKey = $"toprated_{page}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/top_rated?page={page}&language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbSearchResponse>(url);

                return response?.ToMovieDtoList() ?? new();
            }, TimeSpan.FromHours(6));
        }

        public async Task<List<MovieDto>> GetUpcomingMoviesAsync(int page = 1)
        {
            var cacheKey = $"upcoming_{page}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/upcoming?page={page}&language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbSearchResponse>(url);

                return response?.ToMovieDtoList() ?? new();
            }, TimeSpan.FromHours(6));
        }

        public async Task<string?> GetMovieTrailerAsync(int tmdbId)
        {
            var cacheKey = $"trailer_{tmdbId}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/{tmdbId}/videos?language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbVideoResponse>(url);

                return response?.GetTrailerUrl();
            }, TimeSpan.FromDays(7));
        }

        public async Task<List<GenreDto>> GetGenresAsync()
        {
            var cacheKey = "genres";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/genre/movie/list?language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbGenreResponse>(url);

                return response?.ToGenreDtoList() ?? new();
            }, TimeSpan.FromDays(30));
        }

        public async Task<List<MovieDto>> GetSimilarMoviesAsync(int tmdbId, int page = 1)
        {
            var cacheKey = $"similar_{tmdbId}_{page}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/{tmdbId}/similar?page={page}&language={_language}";
                var response = await _httpClient.GetFromJsonAsync<TmdbSearchResponse>(url);

                return response?.ToMovieDtoList() ?? new();
            }, TimeSpan.FromDays(1));
        }

        public async Task<TmdbCreditsResponse?> GetMovieCreditsAsync(int tmdbId)
        {
            var cacheKey = $"credits_{tmdbId}";

            return await _cacheService.GetOrCreateAsync(cacheKey, async () =>
            {
                await _rateLimiter.WaitAsync();

                var url = $"{_baseUrl}/movie/{tmdbId}/credits?language={_language}";
                return await _httpClient.GetFromJsonAsync<TmdbCreditsResponse>(url);
            }, TimeSpan.FromDays(7));
        }
    }
}