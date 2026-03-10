using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;
using MyMovie.Common.Enums;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с фильмами
    /// </summary>
    public interface IMovieService
    {
        /// <summary>
        /// Получить фильм по ID
        /// </summary>
        Task<MovieDto?> GetMovieByIdAsync(int id);

        /// <summary>
        /// Получить фильм по TMDB ID
        /// </summary>
        Task<MovieDto?> GetMovieByTmdbIdAsync(int tmdbId);

        /// <summary>
        /// Поиск фильмов по названию
        /// </summary>
        Task<List<MovieDto>> SearchMoviesAsync(string query, int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить популярные фильмы
        /// </summary>
        Task<List<MovieDto>> GetPopularMoviesAsync(int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить фильмы с высоким рейтингом
        /// </summary>
        Task<List<MovieDto>> GetTopRatedMoviesAsync(int page = 1, ContentType? type = null);

        /// <summary>
        /// Получить предстоящие фильмы
        /// </summary>
        Task<List<MovieDto>> GetUpcomingMoviesAsync(int page = 1);

        /// <summary>
        /// Получить фильмы по жанру
        /// </summary>
        Task<List<MovieDto>> GetMoviesByGenreAsync(int genreId, int page = 1);

        /// <summary>
        /// Получить рекомендации для пользователя
        /// </summary>
        Task<List<MovieDto>> GetRecommendationsForUserAsync(int userId, int count = 10);

        /// <summary>
        /// Сохранить фильм в базу данных (из API)
        /// </summary>
        Task<MovieDto> SaveMovieFromApiAsync(int tmdbId, ContentType type);

        /// <summary>
        /// Проверить, есть ли фильм в избранном у пользователя
        /// </summary>
        Task<bool> IsMovieInUserPlaylistAsync(int userId, int movieId, string playlistName);

        /// <summary>
        /// Получить похожие фильмы
        /// </summary>
        Task<List<MovieDto>> GetSimilarMoviesAsync(int movieId, int count = 6);
    }
}
