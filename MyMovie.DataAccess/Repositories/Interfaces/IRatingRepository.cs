using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с оценками
    /// </summary>
    public interface IRatingRepository : IRepository<UserRating>
    {
        /// <summary>
        /// Получить оценку пользователя для фильма
        /// </summary>
        Task<UserRating?> GetUserRatingAsync(int userId, int movieId);

        /// <summary>
        /// Получить все оценки пользователя
        /// </summary>
        Task<IEnumerable<UserRating>> GetUserRatingsAsync(int userId);

        /// <summary>
        /// Получить все оценки фильма
        /// </summary>
        Task<IEnumerable<UserRating>> GetMovieRatingsAsync(int movieId);

        /// <summary>
        /// Получить среднюю оценку фильма
        /// </summary>
        Task<double?> GetAverageRatingAsync(int movieId);

        /// <summary>
        /// Получить количество оценок фильма
        /// </summary>
        Task<int> GetRatingsCountAsync(int movieId);
    }
}