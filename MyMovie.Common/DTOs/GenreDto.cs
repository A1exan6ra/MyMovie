namespace MyMovie.Common.DTOs
{
    /// <summary>
    /// DTO для жанра
    /// </summary>
    public class GenreDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? TmdbGenreId { get; set; }

        // Для UI
        public string DisplayName => char.ToUpper(Name[0]) + Name.Substring(1);
    }
}