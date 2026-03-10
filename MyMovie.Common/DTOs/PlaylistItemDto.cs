using System;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для элемента плейлиста
    /// </summary>
    public class PlaylistItemDto
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public string? MoviePosterUrl { get; set; }
        public int? ReleaseYear { get; set; }
        public decimal? MovieRating { get; set; }
        public DateTime AddedAt { get; set; }
        public string? Notes { get; set; }
        public int? UserRating { get; set; } // 1-5 звезд
    }
}