using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class MovieMappings
    {
        /// <summary>
        /// Преобразование Movie → MovieDto
        /// </summary>
        public static MovieDto ToDto(this Movie movie)
        {
            if (movie == null) return null;

            return new MovieDto
            {
                Id = movie.Id,
                TmdbId = movie.TmdbId,
                ImdbId = movie.ImdbId,
                Title = movie.Title,
                OriginalTitle = movie.OriginalTitle,
                Description = movie.Description,
                ReleaseYear = movie.ReleaseYear,
                Country = movie.Country,
                Director = movie.Director,
                Actors = movie.Actors?.Split(',').Select(a => a.Trim()).ToList() ?? new(),
                Duration = movie.Duration,
                TmdbRating = movie.TmdbRating,
                VoteCount = movie.VoteCount,
                PosterUrl = movie.PosterUrl,
                BackdropUrl = movie.BackdropUrl,
                TrailerUrl = movie.TrailerUrl,
                ContentType = movie.ContentType,
                AgeRating = movie.AgeRating,
                Status = movie.Status,
                Genres = movie.MovieGenres?
                    .Select(mg => mg.Genre?.Name)
                    .Where(g => g != null)
                    .ToList() ?? new()
            };
        }

        /// <summary>
        /// Преобразование списка Movie → список MovieDto
        /// </summary>
        public static List<MovieDto> ToDtoList(this IEnumerable<Movie> movies)
        {
            return movies?.Select(m => m.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание Movie из данных TMDB API
        /// </summary>
        public static Movie FromTmdbApi(object tmdbMovie, string contentType)
        {
            // Этот метод будет использоваться при интеграции с TMDB API
            return new Movie
            {
                TmdbId = (int)tmdbMovie.GetType().GetProperty("Id")?.GetValue(tmdbMovie),
                Title = (string)tmdbMovie.GetType().GetProperty("Title")?.GetValue(tmdbMovie),
                Description = (string)tmdbMovie.GetType().GetProperty("Overview")?.GetValue(tmdbMovie),
                ReleaseYear = ((DateTime?)tmdbMovie.GetType().GetProperty("ReleaseDate")?.GetValue(tmdbMovie))?.Year,
                TmdbRating = (decimal?)tmdbMovie.GetType().GetProperty("VoteAverage")?.GetValue(tmdbMovie),
                VoteCount = (int?)tmdbMovie.GetType().GetProperty("VoteCount")?.GetValue(tmdbMovie),
                PosterUrl = (string)tmdbMovie.GetType().GetProperty("PosterPath")?.GetValue(tmdbMovie),
                ContentType = contentType,
                LastUpdated = DateTime.UtcNow
            };
        }
    }
}