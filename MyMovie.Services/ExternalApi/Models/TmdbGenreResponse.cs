using System.Text.Json.Serialization;

namespace MyMovie.Services.ExternalApi.Models
{
    /// <summary>
    /// Ответ TMDB API для списка жанров
    /// </summary>
    public class TmdbGenreResponse
    {
        [JsonPropertyName("genres")]
        public List<TmdbGenreItem>? Genres { get; set; }
    }

    public class TmdbGenreItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}