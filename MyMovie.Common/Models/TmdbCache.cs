using System;

namespace MyMovie.Common.Models
{
    public class TmdbCache
    {
        public int Id { get; set; }
        public string Endpoint { get; set; } = string.Empty;
        public string? RequestParams { get; set; }
        public string ResponseData { get; set; } = string.Empty; // JSON
        public DateTime CachedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
    }
}