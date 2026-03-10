using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для "Продолжить просмотр"
    /// </summary>
    public interface IContinueWatchingRepository : IRepository<ContinueWatching>
    {
        /// <summary>
        /// Получить список "Продолжить просмотр" для пользователя
        /// </summary>
        Task<IEnumerable<ContinueWatching>> GetUserContinueWatchingAsync(int userId, int limit = 10);

        /// <summary>
        /// Получить конкретную запись
        /// </summary>
        Task<ContinueWatching?> GetItemAsync(int userId, int movieId, int? seasonNumber = null, int? episodeNumber = null);

        /// <summary>
        /// Обновить или добавить запись
        /// </summary>
        Task<ContinueWatching> AddOrUpdateAsync(ContinueWatching item);

        /// <summary>
        /// Удалить запись (когда досмотрели)
        /// </summary>
        Task RemoveAsync(int userId, int movieId, int? seasonNumber = null, int? episodeNumber = null);

        /// <summary>
        /// Очистить все записи пользователя
        /// </summary>
        Task ClearUserContinueWatchingAsync(int userId);
    }
}