using System;
using System.Collections.Generic;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для комментария
    /// </summary>
    public class CommentDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string? UserAvatarUrl { get; set; }
        public int MovieId { get; set; }
        public int? ParentCommentId { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Для вложенных комментариев
        public List<CommentDto>? Replies { get; set; }

        // Для UI
        public string TimeAgo => GetTimeAgo(CreatedAt);

        private string GetTimeAgo(DateTime date)
        {
            var diff = DateTime.UtcNow - date;

            if (diff.TotalMinutes < 1)
                return "только что";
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