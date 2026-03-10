using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с историей просмотров
    /// (из блока "История просмотров" в макете)
    /// </summary>
    public interface IWatchHistoryService
    {
        /// <summary>
        /// Добавить запись в историю просмотров
        /// </summary>
        Task<bool> AddToHistoryAsync(int userId, int movieId, int progressSeconds, bool isCompleted = false);

        /// <summary>
        /// Обновить прогресс просмотра
        /// </summary>
        Task<bool> UpdateProgressAsync(int userId, int movieId, int progressSeconds, bool isCompleted = false);

        /// <summary>
        /// Получить историю просмотров пользователя
        /// </summary>
        Task<List<WatchHistoryDto>> GetUserHistoryAsync(int userId, int page = 1, int pageSize = 20);

        /// <summary>
        /// Получить историю просмотров за сегодня (как в макете)
        /// </summary>
        Task<List<WatchHistoryDto>> GetTodayHistoryAsync(int userId);

        /// <summary>
        /// Получить историю просмотров за вчера
        /// </summary>
        Task<List<WatchHistoryDto>> GetYesterdayHistoryAsync(int userId);

        /// <summary>
        /// Получить историю просмотров за эту неделю
        /// </summary>
        Task<List<WatchHistoryDto>> GetThisWeekHistoryAsync(int userId);

        /// <summary>
        /// Получить историю просмотров за месяц
        /// </summary>
        Task<List<WatchHistoryDto>> GetThisMonthHistoryAsync(int userId);

        /// <summary>
        /// Получить историю просмотров по дате
        /// </summary>
        Task<List<WatchHistoryDto>> GetHistoryByDateAsync(int userId, DateTime date);

        /// <summary>
        /// Очистить всю историю просмотров (как в макете)
        /// </summary>
        Task<bool> ClearAllHistoryAsync(int userId);

        /// <summary>
        /// Удалить конкретную запись из истории
        /// </summary>
        Task<bool> RemoveFromHistoryAsync(int historyId);

        /// <summary>
        /// Получить статистику просмотров по дням
        /// </summary>
        Task<Dictionary<DateTime, int>> GetWatchStatisticsAsync(int userId, int days = 30);
    }
}