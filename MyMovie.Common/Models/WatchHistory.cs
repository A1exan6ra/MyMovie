using System;

namespace MyMovie.Common.Models
{
    public class WatchHistory
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int MovieId { get; set; }
        public DateTime WatchedAt { get; set; } = DateTime.UtcNow;
        public int ProgressSeconds { get; set; } = 0;
        public decimal ProgressPercentage { get; set; } = 0;
        public bool IsCompleted { get; set; } = false;
        public string? DeviceInfo { get; set; }

        // Навигационные свойства
        public User? User { get; set; }
        public Movie? Movie { get; set; }
    }
}