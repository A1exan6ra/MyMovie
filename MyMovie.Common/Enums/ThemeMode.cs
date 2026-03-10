namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Тема оформления приложения
    /// (из блока настроек "Тема оформления")
    /// </summary>
    public enum ThemeMode
    {
        /// <summary>
        /// Светлая тема
        /// </summary>
        Light = 0,

        /// <summary>
        /// Темная тема (как в макете)
        /// </summary>
        Dark = 1,

        /// <summary>
        /// Автоматически (следует за системой)
        /// </summary>
        System = 2
    }

    public static class ThemeModeExtensions
    {
        public static string GetDisplayName(this ThemeMode theme)
        {
            return theme switch
            {
                ThemeMode.Light => "Светлая",
                ThemeMode.Dark => "Тёмная",
                ThemeMode.System => "Как в системе",
                _ => "Тёмная"
            };
        }

        public static string GetBackgroundColor(this ThemeMode theme)
        {
            return theme switch
            {
                ThemeMode.Light => "#FFFFFF",
                ThemeMode.Dark => "#0A0A0A", // как в макете
                ThemeMode.System => "#1E1E1E",
                _ => "#0A0A0A"
            };
        }

        public static string GetTextColor(this ThemeMode theme)
        {
            return theme switch
            {
                ThemeMode.Light => "#000000",
                ThemeMode.Dark => "#FFFFFF",
                ThemeMode.System => "#FFFFFF",
                _ => "#FFFFFF"
            };
        }
    }
}