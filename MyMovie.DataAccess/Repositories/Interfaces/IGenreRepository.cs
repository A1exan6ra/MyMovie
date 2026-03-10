using MyMovie.Common.Models;
using MyMovie.Common.Enums;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с жанрами
    /// </summary>
    public interface IGenreRepository : IRepository<Genre>
    {
        /// <summary>
        /// Получить жанр по TMDB ID
        /// </summary>
        Task<Genre?> GetByTmdbIdAsync(int tmdbGenreId);

        /// <summary>
        /// Получить жанры для фильма
        /// </summary>
        Task<IEnumerable<Genre>> GetMovieGenresAsync(int movieId);

        /// <summary>
        /// Получить популярные жанры (с количеством фильмов)
        /// </summary>
        Task<IEnumerable<dynamic>> GetPopularGenresWithCountAsync(int limit = 10);

        /// <summary>
        /// Добавить жанры из TMDB (синхронизация)
        /// </summary>
        Task SyncGenresAsync(IEnumerable<Genre> genres);
    }
}