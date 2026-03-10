namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Ключи для кэширования
    /// </summary>
    public static class CacheKeys
    {
        // Пользователи
        public const string UserById = "user_{0}"; // user_5
        public const string UserByEmail = "user_email_{0}"; // user_email_admin@mail.com
        public const string AllUsers = "all_users";

        // Фильмы
        public const string MovieById = "movie_{0}"; // movie_123
        public const string MovieByTmdbId = "movie_tmdb_{0}"; // movie_tmdb_603
        public const string PopularMovies = "popular_movies_page_{0}"; // popular_movies_page_1
        public const string TopRatedMovies = "top_rated_movies_page_{0}";
        public const string UpcomingMovies = "upcoming_movies_page_{0}";
        public const string MovieSearch = "movie_search_{0}_page_{1}"; // movie_search_матрица_page_1

        // Жанры
        public const string AllGenres = "all_genres";
        public const string GenresByType = "genres_type_{0}"; // genres_type_Movie

        // Плейлисты
        public const string UserPlaylists = "user_{0}_playlists"; // user_5_playlists
        public const string PlaylistById = "playlist_{0}"; // playlist_10
        public const string PlaylistItems = "playlist_{0}_items_page_{1}"; // playlist_10_items_page_1

        // История
        public const string UserHistory = "user_{0}_history_page_{1}";
        public const string TodayHistory = "user_{0}_history_today";
        public const string ContinueWatching = "user_{0}_continue_watching";

        // Статистика
        public const string UserStatistics = "user_{0}_statistics";
        public const string MovieStatistics = "movie_{0}_statistics";

        // TMDB
        public const string TmdbGenres = "tmdb_genres_{0}"; // tmdb_genres_movie
        public const string TmdbConfiguration = "tmdb_configuration";

        /// <summary>
        /// Время жизни кэша (в секундах)
        /// </summary>
        public static class Duration
        {
            public const int Short = 300; // 5 минут
            public const int Medium = 3600; // 1 час
            public const int Long = 86400; // 24 часа
            public const int VeryLong = 604800; // 7 дней
        }
    }
}