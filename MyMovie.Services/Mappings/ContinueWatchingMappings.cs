using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class ContinueWatchingMappings
    {
        /// <summary>
        /// Преобразование ContinueWatching → ContinueWatchingDto
        /// </summary>
        public static ContinueWatchingDto ToDto(this ContinueWatching item)
        {
            if (item == null) return null;

            return new ContinueWatchingDto
            {
                Id = item.Id,
                UserId = item.UserId,
                MovieId = item.MovieId,
                MovieTitle = item.Movie?.Title ?? "Неизвестно",
                MoviePosterUrl = item.Movie?.PosterUrl,
                MovieDescription = item.Movie?.Description,
                Duration = item.Movie?.Duration,
                ProgressSeconds = item.ProgressSeconds,
                ProgressPercentage = item.ProgressPercentage,
                LastWatched = item.LastWatched,
                SeasonNumber = item.SeasonNumber,
                EpisodeNumber = item.EpisodeNumber,
                EpisodeTitle = item.EpisodeTitle
            };
        }

        /// <summary>
        /// Преобразование списка ContinueWatching → список ContinueWatchingDto
        /// </summary>
        public static List<ContinueWatchingDto> ToDtoList(this IEnumerable<ContinueWatching> items)
        {
            return items?.Select(i => i.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание или обновление ContinueWatching из прогресса
        /// </summary>
        public static ContinueWatching FromProgress(int userId, int movieId, int progressSeconds,
            int? seasonNumber = null, int? episodeNumber = null, string? episodeTitle = null)
        {
            return new ContinueWatching
            {
                UserId = userId,
                MovieId = movieId,
                ProgressSeconds = progressSeconds,
                ProgressPercentage = Math.Round((progressSeconds / 7200m) * 100, 2),
                LastWatched = DateTime.UtcNow,
                SeasonNumber = seasonNumber,
                EpisodeNumber = episodeNumber,
                EpisodeTitle = episodeTitle
            };
        }
    }
}