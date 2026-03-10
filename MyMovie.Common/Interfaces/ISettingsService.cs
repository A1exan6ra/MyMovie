using System.Threading.Tasks;
using MyMovie.Common.DTOs;
using MyMovie.Common.Enums;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с настройками пользователя
    /// (из блока "Настройки аккаунта" в макете)
    /// </summary>
    public interface ISettingsService
    {
        /// <summary>
        /// Получить настройки пользователя
        /// </summary>
        Task<UserDto?> GetUserSettingsAsync(int userId);

        /// <summary>
        /// Обновить настройки уведомлений
        /// </summary>
        Task<bool> UpdateNotificationSettingsAsync(int userId,
            bool pushEnabled, bool emailEnabled, bool remindersEnabled);

        /// <summary>
        /// Обновить настройки внешнего вида
        /// </summary>
        Task<bool> UpdateAppearanceSettingsAsync(int userId,
            ThemeMode themeMode, string accentColor);

        /// <summary>
        /// Обновить настройки хранилища
        /// </summary>
        Task<bool> UpdateStorageSettingsAsync(int userId,
            string? downloadPath, bool autoSaveHistory);

        /// <summary>
        /// Обновить настройки безопасности
        /// </summary>
        Task<bool> UpdateSecuritySettingsAsync(int userId,
            bool twoFactorEnabled, string? twoFactorSecret = null);

        /// <summary>
        /// Обновить профиль пользователя
        /// </summary>
        Task<bool> UpdateProfileAsync(int userId, string username, string email, string? avatarUrl);

        /// <summary>
        /// Экспортировать данные пользователя
        /// </summary>
        Task<byte[]?> ExportUserDataAsync(int userId);

        /// <summary>
        /// Удалить все данные пользователя (из опасной зоны)
        /// </summary>
        Task<bool> DeleteAllUserDataAsync(int userId);

        /// <summary>
        /// Деактивировать аккаунт (из опасной зоны)
        /// </summary>
        Task<bool> DeactivateAccountAsync(int userId);
    }
}