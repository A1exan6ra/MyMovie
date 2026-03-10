using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class UserMappings
    {
        /// <summary>
        /// Преобразование User → UserDto
        /// </summary>
        public static UserDto ToDto(this User user)
        {
            if (user == null) return null;

            return new UserDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                AvatarUrl = user.AvatarUrl,
                SubscriptionType = user.SubscriptionType,
                SubscriptionExpiryDate = user.SubscriptionExpiryDate,
                CreatedAt = user.CreatedAt,
                LastLoginAt = user.LastLoginAt,
                IsActive = user.IsActive,

                // Настройки
                PushNotificationsEnabled = user.PushNotificationsEnabled,
                EmailDigestEnabled = user.EmailDigestEnabled,
                RemindersEnabled = user.RemindersEnabled,
                ThemeMode = user.ThemeMode,
                AccentColor = user.AccentColor,
                DownloadPath = user.DownloadPath,
                AutoSaveHistory = user.AutoSaveHistory,
                TwoFactorEnabled = user.TwoFactorEnabled
            };
        }

        /// <summary>
        /// Преобразование RegisterDto → User (для создания)
        /// </summary>
        public static User ToEntity(this RegisterDto registerDto)
        {
            if (registerDto == null) return null;

            return new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                SubscriptionType = "Free",
                ThemeMode = "Dark",
                AccentColor = "#00BFFF",
                AutoSaveHistory = true
            };
        }

        /// <summary>
        /// Обновление User из UserDto
        /// </summary>
        public static void UpdateFromDto(this User user, UserDto userDto)
        {
            if (userDto == null) return;

            user.Username = userDto.Username;
            user.Email = userDto.Email;
            user.AvatarUrl = userDto.AvatarUrl;
            user.PushNotificationsEnabled = userDto.PushNotificationsEnabled;
            user.EmailDigestEnabled = userDto.EmailDigestEnabled;
            user.RemindersEnabled = userDto.RemindersEnabled;
            user.ThemeMode = userDto.ThemeMode;
            user.AccentColor = userDto.AccentColor;
            user.DownloadPath = userDto.DownloadPath;
            user.AutoSaveHistory = userDto.AutoSaveHistory;
            user.TwoFactorEnabled = userDto.TwoFactorEnabled;
        }
    }
}