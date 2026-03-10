using System.Text.Json.Serialization;

namespace MyMovie.Services.ExternalApi.Models
{
    /// <summary>
    /// Ответ TMDB API для детальной информации о фильме
    /// </summary>
    public class TmdbMovieResponse
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("imdb_id")]
        public string? ImdbId { get; set; }

        [JsonPropertyName("title")]
        public string? Title { get; set; }

        [JsonPropertyName("original_title")]
        public string? OriginalTitle { get; set; }

        [JsonPropertyName("overview")]
        public string? Overview { get; set; }

        [JsonPropertyName("release_date")]
        public string? ReleaseDate { get; set; }

        [JsonPropertyName("runtime")]
        public int? Runtime { get; set; }

        [JsonPropertyName("vote_average")]
        public decimal? VoteAverage { get; set; }

        [JsonPropertyName("vote_count")]
        public int? VoteCount { get; set; }

        [JsonPropertyName("poster_path")]
        public string? PosterPath { get; set; }

        [JsonPropertyName("backdrop_path")]
        public string? BackdropPath { get; set; }

        [JsonPropertyName("genres")]
        public List<TmdbGenre>? Genres { get; set; }

        [JsonPropertyName("production_countries")]
        public List<TmdbCountry>? ProductionCountries { get; set; }

        [JsonPropertyName("spoken_languages")]
        public List<TmdbLanguage>? SpokenLanguages { get; set; }

        [JsonPropertyName("status")]
        public string? Status { get; set; }

        [JsonPropertyName("tagline")]
        public string? Tagline { get; set; }

        [JsonPropertyName("budget")]
        public long? Budget { get; set; }

        [JsonPropertyName("revenue")]
        public long? Revenue { get; set; }
    }

    public class TmdbGenre
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class TmdbCountry
    {
        [JsonPropertyName("iso_3166_1")]
        public string? Iso { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }

    public class TmdbLanguage
    {
        [JsonPropertyName("iso_639_1")]
        public string? Iso { get; set; }

        [JsonPropertyName("name")]
        public string? Name { get; set; }
    }
}