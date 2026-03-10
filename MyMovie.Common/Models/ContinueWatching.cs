using System;

namespace MyMovie.Common.Models
{
    public class ContinueWatching
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public int ProgressSeconds { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime LastWatched { get; set; } = DateTime.UtcNow;

        // Для сериалов
        public int? SeasonNumber { get; set; }
        public int? EpisodeNumber { get; set; }
        public string? EpisodeTitle { get; set; }
        public int? EpisodeTmdbId { get; set; }

        // Навигационные свойства
        public User? User { get; set; }
        public Movie? Movie { get; set; }
    }
}