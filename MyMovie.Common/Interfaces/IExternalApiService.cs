using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;
using MyMovie.Common.Enums;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с внешними API (TMDB)
    /// </summary>
    public interface IExternalApiService
    {
        /// <summary>
        /// Поиск фильмов в TMDB
        /// </summary>
        Task<List<MovieDto>> SearchMoviesAsync(string query, int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить детальную информацию о фильме
        /// </summary>
        Task<MovieDto?> GetMovieDetailsAsync(int tmdbId, ContentType type);

        /// <summary>
        /// Получить популярные фильмы
        /// </summary>
        Task<List<MovieDto>> GetPopularAsync(int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить фильмы с высоким рейтингом
        /// </summary>
        Task<List<MovieDto>> GetTopRatedAsync(int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить предстоящие фильмы
        /// </summary>
        Task<List<MovieDto>> GetUpcomingAsync(int page = 1);

        /// <summary>
        /// Получить трейлер фильма
        /// </summary>
        Task<string?> GetMovieTrailerAsync(int tmdbId, ContentType type);

        /// <summary>
        /// Получить похожие фильмы
        /// </summary>
        Task<List<MovieDto>> GetSimilarAsync(int tmdbId, ContentType type, int page = 1);

        /// <summary>
        /// Получить жанры из TMDB
        /// </summary>
        Task<List<GenreDto>> GetGenresAsync(ContentType type);

        /// <summary>
        /// Проверить соединение с API
        /// </summary>
        Task<bool> TestConnectionAsync();
    }
}