using System.Text.Json.Serialization;

namespace MyMovie.Services.ExternalApi.Models
{
    /// <summary>
    /// Ответ TMDB API для видео (трейлеры)
    /// </summary>
    public class TmdbVideoResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("results")]
        public List<TmdbVideo>? Results { get; set; }
    }

    public class TmdbVideo
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }

        [JsonPropertyName("key")]
        public string? Key { get; set; }  // YouTube ключ

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("site")]
        public string? Site { get; set; }  // YouTube, Vimeo и т.д.

        [JsonPropertyName("size")]
        public int Size { get; set; }  // 360, 480, 720, 1080

        [JsonPropertyName("type")]
        public string? Type { get; set; }  // Trailer, Teaser, Clip

        [JsonPropertyName("official")]
        public bool Official { get; set; }

        [JsonPropertyName("published_at")]
        public string? PublishedAt { get; set; }
    }
}