namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Общие константы приложения
    /// </summary>
    public static class AppConstants
    {
        // Информация о приложении
        public const string AppName = "MyMovie";
        public const string AppFullName = "MyMovie Guide";
        public const string AppVersion = "1.0.0";
        public const string AppCompany = "MyMovie Studio";
        public const string AppWebsite = "https://mymovie.app";

        // Настройки по умолчанию (из макета)
        public const string DefaultTheme = "Dark";
        public const string DefaultAccentColor = "#00BFFF";
        public const string DefaultAvatarUrl = "/images/default-avatar.png";

        // Пути
        public const string DefaultDownloadPath = "C:\\Users\\{0}\\Movies";
        public const string ImagesFolder = "Images";
        public const string CacheFolder = "Cache";
        public const string LogsFolder = "Logs";

        // Размеры
        public const int MaxUsernameLength = 50;
        public const int MaxEmailLength = 100;
        public const int MaxPasswordLength = 100;
        public const int MinPasswordLength = 6;
        public const int MaxPlaylistNameLength = 100;
        public const int MaxCommentLength = 1000;
        public const int MaxReviewLength = 500;

        // Лимиты
        public const int MaxPlaylistsPerUser = 50;
        public const int MaxMoviesPerPlaylist = 500;
        public const int MaxWatchHistoryItems = 1000;
        public const int MaxCommentsPerDay = 20;

        // Временные интервалы
        public const int SessionTimeoutMinutes = 30;
        public const int RememberMeDays = 30;
        public const int TrialDays = 14;

        // Форматы
        public const string DateFormat = "dd.MM.yyyy";
        public const string TimeFormat = "HH:mm";
        public const string DateTimeFormat = "dd.MM.yyyy HH:mm";
        public const string TimeAgoFormat = "{0} {1} назад";

        // Единицы измерения
        public const int SecondsInMinute = 60;
        public const int MinutesInHour = 60;
        public const int HoursInDay = 24;
        public const int DaysInWeek = 7;
        public const int DaysInMonth = 30;
    }
}