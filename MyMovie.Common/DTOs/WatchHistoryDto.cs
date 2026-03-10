using System;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для истории просмотров (из блока "История")
    /// </summary>
    public class WatchHistoryDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string? MoviePosterUrl { get; set; }
        public string? MovieDescription { get; set; }
        public int? ReleaseYear { get; set; }
        public decimal? MovieRating { get; set; }
        public DateTime WatchedAt { get; set; }
        public int ProgressSeconds { get; set; }
        public decimal ProgressPercentage { get; set; }
        public bool IsCompleted { get; set; }

        // Для отображения в UI
        public string TimeAgo => GetTimeAgo(WatchedAt);
        public string ProgressText => IsCompleted ? "Просмотрено" : $"{ProgressPercentage:F0}%";

        private string GetTimeAgo(DateTime date)
        {
            var diff = DateTime.UtcNow - date;

            if (diff.TotalMinutes < 60)
                return $"{diff.Minutes} мин назад";
            if (diff.TotalHours < 24)
                return $"{diff.Hours} ч назад";
            if (diff.TotalDays < 7)
                return $"{diff.Days} дн назад";

            return date.ToString("dd.MM.yyyy");
        }
    }
}