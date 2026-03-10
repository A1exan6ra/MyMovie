namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы с датами и временем
    /// </summary>
    public static class DateTimeHelper
    {
        /// <summary>
        /// Получить дату в формате "только что", "5 мин назад" и т.д.
        /// </summary>
        public static string GetTimeAgo(DateTime dateTime)
        {
            var diff = DateTime.UtcNow - dateTime;

            if (diff.TotalSeconds < 60)
                return "только что";

            if (diff.TotalMinutes < 60)
                return $"{diff.Minutes} мин назад";

            if (diff.TotalHours < 24)
                return $"{diff.Hours} ч назад";

            if (diff.TotalDays < 7)
                return $"{diff.Days} дн назад";

            if (diff.TotalDays < 30)
                return $"{(int)(diff.TotalDays / 7)} нед назад";

            if (diff.TotalDays < 365)
                return $"{(int)(diff.TotalDays / 30)} мес назад";

            return $"{(int)(diff.TotalDays / 365)} лет назад";
        }

        /// <summary>
        /// Форматирование времени (секунды → "1ч 24мин")
        /// </summary>
        public static string FormatSeconds(int seconds)
        {
            var timeSpan = TimeSpan.FromSeconds(seconds);

            if (timeSpan.TotalHours >= 1)
                return $"{(int)timeSpan.TotalHours}ч {timeSpan.Minutes}мин";

            if (timeSpan.TotalMinutes >= 1)
                return $"{timeSpan.Minutes}мин";

            return $"{seconds}сек";
        }

        /// <summary>
        /// Форматирование даты для отображения
        /// </summary>
        public static string FormatDate(DateTime date)
        {
            var today = DateTime.Today;
            var yesterday = today.AddDays(-1);

            if (date.Date == today)
                return $"Сегодня, {date:HH:mm}";

            if (date.Date == yesterday)
                return $"Вчера, {date:HH:mm}";

            if (date.Year == today.Year)
                return date.ToString("dd MMMM, HH:mm");

            return date.ToString("dd MMMM yyyy, HH:mm");
        }

        /// <summary>
        /// Проверка, является ли дата сегодняшней
        /// </summary>
        public static bool IsToday(DateTime date)
        {
            return date.Date == DateTime.Today;
        }

        /// <summary>
        /// Проверка, является ли дата вчерашней
        /// </summary>
        public static bool IsYesterday(DateTime date)
        {
            return date.Date == DateTime.Today.AddDays(-1);
        }

        /// <summary>
        /// Проверка, является ли дата в пределах текущей недели
        /// </summary>
        public static bool IsThisWeek(DateTime date)
        {
            var today = DateTime.Today;
            var startOfWeek = today.AddDays(-(int)today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(7);

            return date.Date >= startOfWeek && date.Date < endOfWeek;
        }

        /// <summary>
        /// Получить начало дня
        /// </summary>
        public static DateTime StartOfDay(DateTime date)
        {
            return date.Date;
        }

        /// <summary>
        /// Получить конец дня
        /// </summary>
        public static DateTime EndOfDay(DateTime date)
        {
            return date.Date.AddDays(1).AddTicks(-1);
        }

        /// <summary>
        /// Получить начало недели (понедельник)
        /// </summary>
        public static DateTime StartOfWeek(DateTime date)
        {
            var diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
            return date.AddDays(-diff).Date;
        }

        /// <summary>
        /// Получить начало месяца
        /// </summary>
        public static DateTime StartOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month, 1);
        }

        /// <summary>
        /// Получить конец месяца
        /// </summary>
        public static DateTime EndOfMonth(DateTime date)
        {
            return new DateTime(date.Year, date.Month,
                DateTime.DaysInMonth(date.Year, date.Month), 23, 59, 59);
        }
    }
}