using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для "Продолжить просмотр"
    /// (правый виджет в макете)
    /// </summary>
    public interface IContinueWatchingService
    {
        /// <summary>
        /// Получить список "Продолжить просмотр" для пользователя
        /// </summary>
        Task<List<ContinueWatchingDto>> GetContinueWatchingAsync(int userId, int count = 5);

        /// <summary>
        /// Добавить или обновить запись в "Продолжить просмотр"
        /// </summary>
        Task<bool> UpdateContinueWatchingAsync(int userId, int movieId, int progressSeconds,
            int? seasonNumber = null, int? episodeNumber = null, string? episodeTitle = null);

        /// <summary>
        /// Удалить из "Продолжить просмотр" (когда досмотрели)
        /// </summary>
        Task<bool> RemoveFromContinueWatchingAsync(int userId, int movieId, int? seasonNumber = null, int? episodeNumber = null);

        /// <summary>
        /// Очистить все "Продолжить просмотр" для пользователя
        /// </summary>
        Task<bool> ClearAllContinueWatchingAsync(int userId);

        /// <summary>
        /// Получить конкретную запись
        /// </summary>
        Task<ContinueWatchingDto?> GetContinueWatchingItemAsync(int userId, int movieId,
            int? seasonNumber = null, int? episodeNumber = null);
    }
}