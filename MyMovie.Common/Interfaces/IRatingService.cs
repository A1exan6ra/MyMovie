using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с оценками
    /// </summary>
    public interface IRatingService
    {
        /// <summary>
        /// Поставить оценку фильму
        /// </summary>
        Task<bool> RateMovieAsync(int userId, int movieId, int rating, string? review = null);

        /// <summary>
        /// Обновить оценку
        /// </summary>
        Task<bool> UpdateRatingAsync(int userId, int movieId, int rating, string? review = null);

        /// <summary>
        /// Удалить оценку
        /// </summary>
        Task<bool> DeleteRatingAsync(int userId, int movieId);

        /// <summary>
        /// Получить оценку пользователя для фильма
        /// </summary>
        Task<UserRatingDto?> GetUserRatingAsync(int userId, int movieId);

        /// <summary>
        /// Получить все оценки пользователя
        /// </summary>
        Task<List<UserRatingDto>> GetUserRatingsAsync(int userId);

        /// <summary>
        /// Получить все оценки фильма
        /// </summary>
        Task<List<UserRatingDto>> GetMovieRatingsAsync(int movieId);

        /// <summary>
        /// Получить среднюю оценку фильма
        /// </summary>
        Task<double> GetAverageRatingAsync(int movieId);

        /// <summary>
        /// Получить количество оценок фильма
        /// </summary>
        Task<int> GetRatingsCountAsync(int movieId);
    }
}