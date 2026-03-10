using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с пользователями
    /// </summary>
    public interface IUserRepository : IRepository<User>
    {
        /// <summary>
        /// Получить пользователя по email
        /// </summary>
        Task<User?> GetByEmailAsync(string email);

        /// <summary>
        /// Получить пользователя по имени пользователя
        /// </summary>
        Task<User?> GetByUsernameAsync(string username);

        /// <summary>
        /// Получить пользователя с его плейлистами
        /// </summary>
        Task<User?> GetUserWithPlaylistsAsync(int userId);

        /// <summary>
        /// Проверить уникальность email
        /// </summary>
        Task<bool> IsEmailUniqueAsync(string email);

        /// <summary>
        /// Проверить уникальность имени пользователя
        /// </summary>
        Task<bool> IsUsernameUniqueAsync(string username);

        /// <summary>
        /// Обновить время последнего входа
        /// </summary>
        Task UpdateLastLoginAsync(int userId);

        /// <summary>
        /// Получить всех активных пользователей
        /// </summary>
        Task<IEnumerable<User>> GetActiveUsersAsync();
    }
}