using System;

namespace MyMovie.Common.Models
{
    public class UserRating
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public int Rating { get; set; } // 1-10
        public string? Review { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // Навигационные свойства
        public User? User { get; set; }
        public Movie? Movie { get; set; }
    }
}