namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Ключи для конфигурации приложения (appsettings.json)
    /// </summary>
    public static class ConfigurationKeys
    {
        // Подключения
        public const string ConnectionStrings = "ConnectionStrings";
        public const string DefaultConnection = "PostgreSQLConnection";

        // API ключи
        public const string ApiKeys = "ApiKeys";
        public const string TmdbApiKey = "ApiKeys:Tmdb";
        public const string KinopoiskApiKey = "ApiKeys:Kinopoisk";
        public const string OmdbApiKey = "ApiKeys:Omdb";

        // Настройки API
        public const string ApiSettings = "ApiSettings";
        public const string TmdbBaseUrl = "ApiSettings:TmdbBaseUrl";
        public const string TmdbLanguage = "ApiSettings:TmdbLanguage";
        public const string TmdbCacheMinutes = "ApiSettings:TmdbCacheMinutes";
        public const string TmdbMaxRequestsPerSecond = "ApiSettings:TmdbMaxRequestsPerSecond";

        // Настройки приложения
        public const string AppSettings = "AppSettings";
        public const string AppName = "AppSettings:AppName";
        public const string AppVersion = "AppSettings:AppVersion";
        public const string DefaultTheme = "AppSettings:DefaultTheme";
        public const string DefaultAccentColor = "AppSettings:DefaultAccentColor";
        public const string DefaultLanguage = "AppSettings:DefaultLanguage";

        // Настройки безопасности
        public const string Security = "Security";
        public const string JwtSecret = "Security:JwtSecret";
        public const string JwtExpirationDays = "Security:JwtExpirationDays";
        public const string PasswordSalt = "Security:PasswordSalt";
        public const string TwoFactorIssuer = "Security:TwoFactorIssuer";

        // Настройки кэширования
        public const string Cache = "Cache";
        public const string CacheEnabled = "Cache:Enabled";
        public const string CacheRedisConnection = "Cache:RedisConnection";
        public const string CacheDefaultMinutes = "Cache:DefaultMinutes";

        // Настройки логирования
        public const string Logging = "Logging";
        public const string LogLevel = "Logging:LogLevel";
        public const string LogFile = "Logging:LogFile";

        // Пути
        public const string Paths = "Paths";
        public const string DownloadPath = "Paths:DownloadPath";
        public const string TempPath = "Paths:TempPath";
        public const string LogPath = "Paths:LogPath";
        public const string ImageCachePath = "Paths:ImageCachePath";
    }
}