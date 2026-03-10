using System.Text.Json.Serialization;

namespace MyMovie.Services.ExternalApi.Models
{
    /// <summary>
    /// Ответ TMDB API для актеров и съемочной группы
    /// </summary>
    public class TmdbCreditsResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("cast")]
        public List<TmdbCast>? Cast { get; set; }

        [JsonPropertyName("crew")]
        public List<TmdbCrew>? Crew { get; set; }
    }

    public class TmdbCast
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("character")]
        public string? Character { get; set; }

        [JsonPropertyName("profile_path")]
        public string? ProfilePath { get; set; }

        [JsonPropertyName("order")]
        public int Order { get; set; }

        [JsonPropertyName("gender")]
        public int Gender { get; set; }
    }

    public class TmdbCrew
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }

        [JsonPropertyName("job")]
        public string? Job { get; set; }

        [JsonPropertyName("department")]
        public string? Department { get; set; }

        [JsonPropertyName("profile_path")]
        public string? ProfilePath { get; set; }
    }
}