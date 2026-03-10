using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с историей просмотров
    /// </summary>
    public interface IWatchHistoryRepository : IRepository<WatchHistory>
    {
        /// <summary>
        /// Получить историю просмотров пользователя
        /// </summary>
        Task<IEnumerable<WatchHistory>> GetUserHistoryAsync(int userId, int limit = 50);

        /// <summary>
        /// Получить историю за сегодня
        /// </summary>
        Task<IEnumerable<WatchHistory>> GetTodayHistoryAsync(int userId);

        /// <summary>
        /// Получить историю за вчера
        /// </summary>
        Task<IEnumerable<WatchHistory>> GetYesterdayHistoryAsync(int userId);

        /// <summary>
        /// Получить историю за эту неделю
        /// </summary>
        Task<IEnumerable<WatchHistory>> GetThisWeekHistoryAsync(int userId);

        /// <summary>
        /// Получить историю по дате
        /// </summary>
        Task<IEnumerable<WatchHistory>> GetHistoryByDateAsync(int userId, DateTime date);

        /// <summary>
        /// Получить последнюю запись для фильма
        /// </summary>
        Task<WatchHistory?> GetLastWatchAsync(int userId, int movieId);

        /// <summary>
        /// Очистить всю историю пользователя
        /// </summary>
        Task ClearUserHistoryAsync(int userId);

        /// <summary>
        /// Получить статистику просмотров по дням
        /// </summary>
        Task<Dictionary<DateTime, int>> GetWatchStatisticsAsync(int userId, int days = 30);
    }
}