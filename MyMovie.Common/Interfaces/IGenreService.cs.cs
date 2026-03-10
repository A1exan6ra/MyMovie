using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;
using MyMovie.Common.Enums;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с жанрами
    /// </summary>
    public interface IGenreService
    {
        /// <summary>
        /// Получить все жанры
        /// </summary>
        Task<List<GenreDto>> GetAllGenresAsync();

        /// <summary>
        /// Получить жанры для определенного типа контента
        /// </summary>
        Task<List<GenreDto>> GetGenresByContentTypeAsync(ContentType contentType);

        /// <summary>
        /// Получить жанр по ID
        /// </summary>
        Task<GenreDto?> GetGenreByIdAsync(int id);

        /// <summary>
        /// Получить жанр по TMDB ID
        /// </summary>
        Task<GenreDto?> GetGenreByTmdbIdAsync(int tmdbGenreId);

        /// <summary>
        /// Обновить жанры из TMDB API
        /// </summary>
        Task<bool> SyncGenresFromTmdbAsync();

        /// <summary>
        /// Получить популярные жанры (для фильтров)
        /// </summary>
        Task<List<GenreDto>> GetPopularGenresAsync(int count = 10);
    }
}