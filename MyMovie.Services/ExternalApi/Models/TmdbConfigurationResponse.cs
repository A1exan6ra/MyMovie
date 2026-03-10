using System.Text.Json.Serialization;

namespace MyMovie.Services.ExternalApi.Models
{
    /// <summary>
    /// Ответ TMDB API с конфигурацией (размеры изображений)
    /// </summary>
    public class TmdbConfigurationResponse
    {
        [JsonPropertyName("images")]
        public TmdbImageConfig? Images { get; set; }

        [JsonPropertyName("change_keys")]
        public List<string>? ChangeKeys { get; set; }
    }

    public class TmdbImageConfig
    {
        [JsonPropertyName("base_url")]
        public string? BaseUrl { get; set; }

        [JsonPropertyName("secure_base_url")]
        public string? SecureBaseUrl { get; set; }

        [JsonPropertyName("backdrop_sizes")]
        public List<string>? BackdropSizes { get; set; }

        [JsonPropertyName("logo_sizes")]
        public List<string>? LogoSizes { get; set; }

        [JsonPropertyName("poster_sizes")]
        public List<string>? PosterSizes { get; set; }

        [JsonPropertyName("profile_sizes")]
        public List<string>? ProfileSizes { get; set; }

        [JsonPropertyName("still_sizes")]
        public List<string>? StillSizes { get; set; }
    }
}