using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с пользователями
    /// </summary>
    public interface IUserService
    {
        /// <summary>
        /// Получить пользователя по ID
        /// </summary>
        Task<UserDto?> GetUserByIdAsync(int id);

        /// <summary>
        /// Получить пользователя по email
        /// </summary>
        Task<UserDto?> GetUserByEmailAsync(string email);

        /// <summary>
        /// Получить пользователя по имени пользователя
        /// </summary>
        Task<UserDto?> GetUserByUsernameAsync(string username);

        /// <summary>
        /// Получить всех пользователей
        /// </summary>
        Task<List<UserDto>> GetAllUsersAsync();

        /// <summary>
        /// Создать нового пользователя
        /// </summary>
        Task<UserDto> CreateUserAsync(RegisterDto registerDto);

        /// <summary>
        /// Обновить данные пользователя
        /// </summary>
        Task<bool> UpdateUserAsync(int id, UserDto userDto);

        /// <summary>
        /// Удалить пользователя
        /// </summary>
        Task<bool> DeleteUserAsync(int id);

        /// <summary>
        /// Обновить аватар пользователя
        /// </summary>
        Task<bool> UpdateAvatarAsync(int userId, string avatarUrl);

        /// <summary>
        /// Обновить подписку пользователя
        /// </summary>
        Task<bool> UpdateSubscriptionAsync(int userId, string subscriptionType, DateTime? expiryDate);

        /// <summary>
        /// Получить статистику пользователя
        /// </summary>
        Task<UserStatisticsDto> GetUserStatisticsAsync(int userId);
    }

    /// <summary>
    /// DTO для статистики пользователя
    /// </summary>
    public class UserStatisticsDto
    {
        public int TotalMoviesWatched { get; set; }
        public int TotalWatchTimeMinutes { get; set; }
        public int PlaylistsCount { get; set; }
        public int RatingsCount { get; set; }
        public int CommentsCount { get; set; }
        public DateTime? LastWatched { get; set; }
        public string? FavoriteGenre { get; set; }
    }
}