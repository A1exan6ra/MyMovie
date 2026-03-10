using System.Collections.Generic;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для фильма/сериала (из TMDB API)
    /// </summary>
    public class MovieDto
    {
        public int Id { get; set; }
        public int TmdbId { get; set; }
        public string? ImdbId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? OriginalTitle { get; set; }
        public string? Description { get; set; }
        public int? ReleaseYear { get; set; }
        public string? Country { get; set; }
        public string? Director { get; set; }
        public List<string>? Actors { get; set; }
        public int? Duration { get; set; } // в минутах
        public decimal? TmdbRating { get; set; }
        public int? VoteCount { get; set; }
        public string? PosterUrl { get; set; }
        public string? BackdropUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public string ContentType { get; set; } = "Movie";
        public string? AgeRating { get; set; }
        public List<string>? Genres { get; set; }
        public string? Status { get; set; }

        // Для UI
        public string? RatingColor => TmdbRating switch
        {
            >= 8 => "#32CD32", // зеленый
            >= 6 => "#FFA500", // оранжевый
            _ => "#FF4444"      // красный
        };
    }
}