using System.Collections.Generic;

namespace MyMovie.Common.Models
{
    public class Genre
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? TmdbGenreId { get; set; }

        // Навигационные свойства
        public ICollection<MovieGenre> MovieGenres { get; set; } = new List<MovieGenre>();
    }
}