using MyMovie.Common.DTOs;
using MyMovie.Services.ExternalApi.Models;

namespace MyMovie.Services.ExternalApi.Mappings
{
    /// <summary>
    /// Маппинг TMDB ответов в наши DTO
    /// </summary>
    public static class TmdbMappings
    {
        public static MovieDto ToMovieDto(this TmdbMovieResponse tmdbMovie)
        {
            if (tmdbMovie == null) return null;

            return new MovieDto
            {
                TmdbId = tmdbMovie.Id,
                ImdbId = tmdbMovie.ImdbId,
                Title = tmdbMovie.Title ?? "",
                OriginalTitle = tmdbMovie.OriginalTitle,
                Description = tmdbMovie.Overview,
                ReleaseYear = ParseYear(tmdbMovie.ReleaseDate),
                Duration = tmdbMovie.Runtime,
                TmdbRating = tmdbMovie.VoteAverage,
                VoteCount = tmdbMovie.VoteCount,
                PosterUrl = tmdbMovie.PosterPath != null
                    ? $"https://image.tmdb.org/t/p/w500{tmdbMovie.PosterPath}"
                    : null,
                BackdropUrl = tmdbMovie.BackdropPath != null
                    ? $"https://image.tmdb.org/t/p/original{tmdbMovie.BackdropPath}"
                    : null,
                Genres = tmdbMovie.Genres?.Select(g => g.Name).ToList() ?? new(),
                Country = tmdbMovie.ProductionCountries?.FirstOrDefault()?.Name,
                Status = tmdbMovie.Status,
                ContentType = "Movie"
            };
        }

        public static List<MovieDto> ToMovieDtoList(this TmdbSearchResponse searchResponse)
        {
            return searchResponse?.Results?
                .Select(r => new MovieDto
                {
                    TmdbId = r.Id,
                    Title = r.Title ?? "",
                    OriginalTitle = r.OriginalTitle,
                    Description = r.Overview,
                    ReleaseYear = ParseYear(r.ReleaseDate),
                    TmdbRating = r.VoteAverage,
                    VoteCount = r.VoteCount,
                    PosterUrl = r.PosterPath != null
                        ? $"https://image.tmdb.org/t/p/w500{r.PosterPath}"
                        : null,
                    BackdropUrl = r.BackdropPath != null
                        ? $"https://image.tmdb.org/t/p/original{r.BackdropPath}"
                        : null,
                    ContentType = r.MediaType == "tv" ? "Series" : "Movie"
                }).ToList() ?? new();
        }

        public static GenreDto ToGenreDto(this TmdbGenreItem tmdbGenre)
        {
            return new GenreDto
            {
                TmdbGenreId = tmdbGenre.Id,
                Name = tmdbGenre.Name?.ToLower() ?? ""
            };
        }

        public static List<GenreDto> ToGenreDtoList(this TmdbGenreResponse genreResponse)
        {
            return genreResponse?.Genres?
                .Select(g => g.ToGenreDto())
                .ToList() ?? new();
        }

        public static string? GetTrailerUrl(this TmdbVideoResponse videoResponse)
        {
            var trailer = videoResponse?.Results?
                .FirstOrDefault(v => v.Site == "YouTube" && v.Type == "Trailer" && v.Official);

            return trailer?.Key != null
                ? $"https://www.youtube.com/watch?v={trailer.Key}"
                : null;
        }

        public static string GetActors(this TmdbCreditsResponse credits)
        {
            if (credits?.Cast == null) return "";

            return string.Join(", ", credits.Cast
                .Where(c => c.Order < 10)  // Топ-10 актеров
                .Select(c => c.Name));
        }

        public static string? GetDirector(this TmdbCreditsResponse credits)
        {
            return credits?.Crew?
                .FirstOrDefault(c => c.Job == "Director" || c.Job == "Director of Photography")
                ?.Name;
        }

        private static int? ParseYear(string? dateString)
        {
            if (string.IsNullOrEmpty(dateString)) return null;

            if (DateTime.TryParse(dateString, out var date))
                return date.Year;

            return null;
        }
    }
}