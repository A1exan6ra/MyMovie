using System;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для оценки пользователя
    /// </summary>
    public class UserRatingDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int MovieId { get; set; }
        public string MovieTitle { get; set; } = string.Empty;
        public int Rating { get; set; } // 1-10
        public string? Review { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}