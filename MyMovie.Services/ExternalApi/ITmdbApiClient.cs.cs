using MyMovie.Common.DTOs;
using MyMovie.Services.ExternalApi.Models;

namespace MyMovie.Services.ExternalApi
{
    /// <summary>
    /// Интерфейс для работы с TMDB API
    /// </summary>
    public interface ITmdbApiClient
    {
        /// <summary>
        /// Поиск фильмов по названию
        /// </summary>
        Task<List<MovieDto>> SearchMoviesAsync(string query, int page = 1);

        /// <summary>
        /// Получить детальную информацию о фильме
        /// </summary>
        Task<MovieDto?> GetMovieDetailsAsync(int tmdbId);

        /// <summary>
        /// Получить популярные фильмы
        /// </summary>
        Task<List<MovieDto>> GetPopularMoviesAsync(int page = 1);

        /// <summary>
        /// Получить фильмы с высоким рейтингом
        /// </summary>
        Task<List<MovieDto>> GetTopRatedMoviesAsync(int page = 1);

        /// <summary>
        /// Получить предстоящие фильмы
        /// </summary>
        Task<List<MovieDto>> GetUpcomingMoviesAsync(int page = 1);

        /// <summary>
        /// Получить трейлер фильма
        /// </summary>
        Task<string?> GetMovieTrailerAsync(int tmdbId);

        /// <summary>
        /// Получить список жанров
        /// </summary>
        Task<List<GenreDto>> GetGenresAsync();

        /// <summary>
        /// Получить похожие фильмы
        /// </summary>
        Task<List<MovieDto>> GetSimilarMoviesAsync(int tmdbId, int page = 1);

        /// <summary>
        /// Получить актеров и съемочную группу
        /// </summary>
        Task<TmdbCreditsResponse?> GetMovieCreditsAsync(int tmdbId);
    }
}