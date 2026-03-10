using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MyMovie.Common.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string SubscriptionType { get; set; } = "Free";
        public DateTime? SubscriptionExpiryDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? LastLoginAt { get; set; }
        public bool IsActive { get; set; } = true;

        // Настройки уведомлений (из макета)
        public bool PushNotificationsEnabled { get; set; } = true;
        public bool EmailDigestEnabled { get; set; } = false;
        public bool RemindersEnabled { get; set; } = true;

        // Настройки внешнего вида (из макета)
        public string ThemeMode { get; set; } = "Dark";
        public string AccentColor { get; set; } = "#00BFFF";

        // Настройки хранилища
        public string? DownloadPath { get; set; }
        public bool AutoSaveHistory { get; set; } = true;

        // Безопасность
        public bool TwoFactorEnabled { get; set; } = false;
        public string? TwoFactorSecret { get; set; }

        // Навигационные свойства
        public ICollection<Playlist> Playlists { get; set; } = new List<Playlist>();
        public ICollection<WatchHistory> WatchHistory { get; set; } = new List<WatchHistory>();
        public ICollection<ContinueWatching> ContinueWatching { get; set; } = new List<ContinueWatching>();
        public ICollection<UserRating> UserRatings { get; set; } = new List<UserRating>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}