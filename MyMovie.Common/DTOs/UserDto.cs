using System;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для пользователя (без пароля и секретных данных)
    /// </summary>
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string SubscriptionType { get; set; } = "Free";
        public DateTime? SubscriptionExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Настройки из макета "Настройки аккаунта"
        public bool PushNotificationsEnabled { get; set; } = true;
        public bool EmailDigestEnabled { get; set; } = false;
        public bool RemindersEnabled { get; set; } = true;
        public string ThemeMode { get; set; } = "Dark";
        public string AccentColor { get; set; } = "#00BFFF";
        public string? DownloadPath { get; set; }
        public bool AutoSaveHistory { get; set; } = true;
        public bool TwoFactorEnabled { get; set; } = false;

        // Статистика (опционально)
        public int PlaylistsCount { get; set; }
        public int WatchedMoviesCount { get; set; }
    }
}