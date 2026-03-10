using System;
using System.Collections.Generic;

namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для плейлиста (из правой панели макета)
    /// </summary>
    public class PlaylistDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icon { get; set; } // эмодзи: ❤️, ⭐, 🏆
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        // Статистика
        public int MoviesCount { get; set; }
        public List<PlaylistItemDto>? Items { get; set; }
    }
}