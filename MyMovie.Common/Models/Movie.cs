using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace MyMovie.Common.Models
{
    public class Movie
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
        public string? Actors { get; set; }  // было Cast в HTML
        public int? Duration { get; set; }
        public decimal? TmdbRating { get; set; }
        public int? VoteCount { get; set; }
        public string? PosterUrl { get; set; }
        public string? BackdropUrl { get; set; }
        public string? TrailerUrl { get; set; }
        public string ContentType { get; set; } = "Movie"; // Movie, Series, Cartoon, Anime
        public string? AgeRating { get; set; }
        public string? Status { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
        public ICollection<PlaylistItem> PlaylistItems { get; set; } = new List<PlaylistItem>();
        public ICollection<WatchHistory> WatchHistory { get; set; } = new List<WatchHistory>();
        public ICollection<ContinueWatching> ContinueWatching { get; set; } = new List<ContinueWatching>();
        public ICollection<UserRating> UserRatings { get; set; } = new List<UserRating>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}