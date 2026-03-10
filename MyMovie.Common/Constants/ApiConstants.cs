namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Константы для работы с внешними API
    /// </summary>
    public static class ApiConstants
    {
        // ===== TMDB API =====
        public const string TmdbBaseUrl = "https://api.themoviedb.org/3";
        public const string TmdbImageBaseUrl = "https://image.tmdb.org/p/t/";
        public const string TmdbPosterSize = "w500";
        public const string TmdbBackdropSize = "original";
        public const string TmdbLogoSize = "w185";
        public const string TmdbProfileSize = "w185";

        // Эндпоинты TMDB
        public const string TmdbMoviePopular = "/movie/popular";
        public const string TmdbMovieTopRated = "/movie/top_rated";
        public const string TmdbMovieUpcoming = "/movie/upcoming";
        public const string TmdbMovieNowPlaying = "/movie/now_playing";
        public const string TmdbMovieDetails = "/movie/{0}";
        public const string TmdbMovieSearch = "/search/movie";
        public const string TmdbMovieSimilar = "/movie/{0}/similar";
        public const string TmdbMovieVideos = "/movie/{0}/videos";
        public const string TmdbMovieGenres = "/genre/movie/list";

        // Для сериалов
        public const string TmdbTvPopular = "/tv/popular";
        public const string TmdbTvTopRated = "/tv/top_rated";
        public const string TmdbTvDetails = "/tv/{0}";
        public const string TmdbTvSearch = "/search/tv";
        public const string TmdbTvSimilar = "/tv/{0}/similar";
        public const string TmdbTvVideos = "/tv/{0}/videos";
        public const string TmdbTvGenres = "/genre/tv/list";

        // Параметры запросов
        public const string TmdbLanguage = "ru-RU";
        public const string TmdbIncludeAdult = "false";

        // Кэширование
        public const int TmdbCacheMinutes = 60; // Кэшировать на час
        public const int TmdbSearchCacheMinutes = 15; // Поиск кэшировать на 15 минут

        // Лимиты
        public const int TmdbMaxRequestsPerSecond = 40;
        public const int TmdbMaxRequestsPerDay = 40000;
        public const int TmdbDefaultPageSize = 20;

        // Заголовки
        public const string TmdbApiKeyHeader = "Authorization";
        public const string TmdbApiKeyPrefix = "Bearer ";

        // YouTube
        public const string YouTubeBaseUrl = "https://www.youtube.com/watch?v=";
        public const string YouTubeEmbedUrl = "https://www.youtube.com/embed/";
        public const string YouTubeThumbnailUrl = "https://img.youtube.com/vi/{0}/maxresdefault.jpg";
    }
}