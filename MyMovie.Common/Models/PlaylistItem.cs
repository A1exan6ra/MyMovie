using System;

namespace MyMovie.Common.Models
{
    public class PlaylistItem
    {
        public int Id { get; set; }
        public int PlaylistId { get; set; }
        public int MovieId { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
        public int? UserRating { get; set; } // 1-5 звезд

        // Навигационные свойства
        public Playlist? Playlist { get; set; }
        public Movie? Movie { get; set; }
    }
}