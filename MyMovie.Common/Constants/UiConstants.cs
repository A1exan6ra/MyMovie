namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Константы для пользовательского интерфейса
    /// (из макетов HTML)
    /// </summary>
    public static class UiConstants
    {
        // Цвета (из макета)
        public static class Colors
        {
            public const string Background = "#0A0A0A";
            public const string PanelBackground = "#1E1E1E";
            public const string CardBackground = "#1A1A1A";
            public const string BorderColor = "#2D2D2D";
            public const string TextPrimary = "#FFFFFF";
            public const string TextSecondary = "#B0B0B0";
            public const string TextMuted = "#6B6B6B";
            public const string Accent = "#00BFFF";
            public const string Success = "#32CD32";
            public const string Warning = "#FFA500";
            public const string Danger = "#d32f2f";
            public const string DangerBg = "#2A1A1A";
            public const string InputBg = "#252525";
            public const string InputBorder = "#3D3D3D";
            public const string HoverBg = "#2D2D2D";
            public const string ActiveBg = "#2D2D2D";
            public const string ProgressBg = "#3D3D3D";
            public const string ProgressFill = "#32CD32";
            public const string BadgeBg = "#003349";
            public const string RatingHigh = "#32CD32";
            public const string RatingMedium = "#FFA500";
            public const string RatingLow = "#FF4444";
        }

        // Размеры (из макета)
        public static class Sizes
        {
            public const int AppWidth = 1440;
            public const int AppHeight = 900;
            public const int LeftPanelWidth = 70; // в процентах
            public const int RightPanelWidth = 30; // в процентах

            public const int AvatarLarge = 100;
            public const int AvatarMedium = 48;
            public const int PosterWidth = 200;
            public const int PosterHeight = 300;
            public const int MiniPosterWidth = 50;
            public const int MiniPosterHeight = 70;

            public const int ToggleWidth = 48;
            public const int ToggleHeight = 24;
            public const int ToggleKnobSize = 20;

            public const int IconButtonSize = 44;
            public const int RatingBadgeSize = 40;
            public const int MenuDotsSize = 36;

            public const int GridColumns = 4;
            public const int GridGap = 18;

            public const int BorderRadius = 8;
            public const int BorderRadiusLarge = 16;
            public const int BorderRadiusRound = 30;
            public const int BorderRadiusCircle = 50;
        }

        // Иконки (эмодзи из макета)
        public static class Icons
        {
            // Навигация
            public const string Home = "🏠";
            public const string Playlists = "📋";
            public const string History = "📜";
            public const string Settings = "⚙️";

            // Плейлисты
            public const string WatchLater = "❤️";
            public const string Favorite = "⭐";
            public const string Top100 = "🏆";
            public const string Movies = "🎬";
            public const string Series = "📺";
            public const string Cartoons = "🐭";
            public const string Anime = "🗾";

            // Действия
            public const string Add = "➕";
            public const string Delete = "🗑️";
            public const string Edit = "✎";
            public const string Save = "💾";
            public const string Play = "▶";
            public const string Check = "✓";
            public const string Menu = "⋯";
            public const string Search = "🔍";
            public const string Mic = "🎤";
            public const string Filter = "⏚";

            // Разделы
            public const string Profile = "👤";
            public const string Notifications = "🔔";
            public const string Appearance = "🎨";
            public const string Storage = "🗂️";
            public const string Security = "🔒";
            public const string Danger = "⚠️";

            // Рейтинги
            public const string Star = "⭐";
            public const string Heart = "❤️";
            public const string Trophy = "🏆";
        }

        // Тексты (из макета)
        public static class Texts
        {
            // Заголовки
            public const string SettingsTitle = "Настройки аккаунта";
            public const string HistoryTitle = "История просмотров";
            public const string PlaylistsTitle = "Плейлисты";
            public const string HomeTitle = "Домашняя страница";

            // Кнопки
            public const string SaveChanges = "Сохранить изменения";
            public const string ClearHistory = "Очистить историю";
            public const string ViewAll = "Все плейлисты →";

            // Разделы настроек
            public const string ProfileSection = "Профиль";
            public const string NotificationsSection = "Уведомления";
            public const string AppearanceSection = "Тема оформления";
            public const string StorageSection = "Хранилище";
            public const string SecuritySection = "Безопасность";
            public const string DangerZone = "Опасная зона";

            // Виджеты
            public const string FavoritePlaylists = "ИЗБРАННЫЕ ПЛЕЙЛИСТЫ";
            public const string ContinueWatching = "ПРОДОЛЖИТЬ ПРОСМОТР";

            // Фильтры
            public const string Genre = "Жанр";
            public const string Year = "Год выпуска";
            public const string MinRating = "Мин. оценка 7+";

            // Вкладки
            public const string Movies = "Кинофильмы";
            public const string TvSeries = "Телесериалы";
            public const string Cartoons = "Мультфильмы";
            public const string Anime = "Аниме";

            // Статусы
            public const string Watched = "просмотрено";
            public const string Today = "Сегодня";
            public const string Yesterday = "Вчера";
            public const string ThisWeek = "На этой неделе";

            // Опасная зона
            public const string DeleteAllData = "Удалить все данные";
            public const string DeactivateAccount = "Деактивировать аккаунт";
            public const string DangerWarning = "Эти действия необратимы. Все плейлисты и история будут удалены.";
        }
    }
}