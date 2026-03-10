using System;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для "Продолжить просмотр" (правый виджет)
    /// </summary>
    public class ContinueWatchingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string? MoviePosterUrl { get; set; }
        public string? MovieDescription { get; set; }
        public int? Duration { get; set; }
        public int ProgressSeconds { get; set; }
        public decimal ProgressPercentage { get; set; }
        public DateTime LastWatched { get; set; }

        // Для сериалов
        public int? SeasonNumber { get; set; }
        public int? EpisodeNumber { get; set; }
        public string? EpisodeTitle { get; set; }

        // Для отображения в UI
        public string TimeLeft
        {
            get
            {
                if (Duration.HasValue && Duration.Value > 0)
                {
                    var left = Duration.Value - (ProgressSeconds / 60);
                    if (left > 0)
                        return $"осталось {left} мин";
                }
                return string.Empty;
            }
        }

        public string EpisodeInfo
        {
            get
            {
                if (SeasonNumber.HasValue && EpisodeNumber.HasValue)
                    return $"с {SeasonNumber} сезон {EpisodeNumber} серия";
                return string.Empty;
            }
        }
    }
}