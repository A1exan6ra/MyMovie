namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Статус фильма/сериала (из TMDB API)
    /// </summary>
    public enum MovieStatus
    {
        /// <summary>
        /// Вышел
        /// </summary>
        Released = 0,

        /// <summary>
        /// Планируется
        /// </summary>
        Planned = 1,

        /// <summary>
        /// В производстве
        /// </summary>
        InProduction = 2,

        /// <summary>
        /// Пост-продакшн
        /// </summary>
        PostProduction = 3,

        /// <summary>
        /// Отменен
        /// </summary>
        Canceled = 4,

        /// <summary>
        /// Слух (не подтверждено)
        /// </summary>
        Rumored = 5
    }

    public static class MovieStatusExtensions
    {
        public static string GetDisplayName(this MovieStatus status)
        {
            return status switch
            {
                MovieStatus.Released => "Вышел",
                MovieStatus.Planned => "Планируется",
                MovieStatus.InProduction => "В производстве",
                MovieStatus.PostProduction => "Пост-продакшн",
                MovieStatus.Canceled => "Отменен",
                MovieStatus.Rumored => "Слухи",
                _ => "Неизвестно"
            };
        }

        public static string GetColor(this MovieStatus status)
        {
            return status switch
            {
                MovieStatus.Released => "#32CD32",      // зеленый
                MovieStatus.Planned => "#FFA500",       // оранжевый
                MovieStatus.InProduction => "#00BFFF",   // голубой
                MovieStatus.PostProduction => "#9370DB", // фиолетовый
                MovieStatus.Canceled => "#FF4444",       // красный
                MovieStatus.Rumored => "#9E9E9E",        // серый
                _ => "#9E9E9E"
            };
        }

        public static MovieStatus FromTmdbString(string? status)
        {
            return status?.ToLower() switch
            {
                "released" => MovieStatus.Released,
                "planned" => MovieStatus.Planned,
                "in production" => MovieStatus.InProduction,
                "post production" => MovieStatus.PostProduction,
                "canceled" => MovieStatus.Canceled,
                "rumored" => MovieStatus.Rumored,
                _ => MovieStatus.Released
            };
        }
    }
}