using MyMovie.Common.Models;
using MyMovie.Common.Enums;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с фильмами
    /// </summary>
    public interface IMovieRepository : IRepository<Movie>
    {
        /// <summary>
        /// Получить фильм по TMDB ID
        /// </summary>
        Task<Movie?> GetByTmdbIdAsync(int tmdbId, ContentType? contentType = null);

        /// <summary>
        /// Получить фильмы по названию (поиск)
        /// </summary>
        Task<IEnumerable<Movie>> SearchByTitleAsync(string searchTerm, int limit = 20);

        /// <summary>
        /// Получить популярные фильмы
        /// </summary>
        Task<IEnumerable<Movie>> GetPopularMoviesAsync(int limit = 20);

        /// <summary>
        /// Получить фильмы по жанру
        /// </summary>
        Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId, int limit = 20);

        /// <summary>
        /// Получить фильмы по типу контента
        /// </summary>
        Task<IEnumerable<Movie>> GetMoviesByContentTypeAsync(ContentType contentType, int limit = 20);

        /// <summary>
        /// Получить фильм со всеми связанными данными
        /// </summary>
        Task<Movie?> GetMovieWithDetailsAsync(int movieId);

        /// <summary>
        /// Проверить существование фильма по TMDB ID
        /// </summary>
        Task<bool> ExistsByTmdbIdAsync(int tmdbId, ContentType contentType);
    }
}