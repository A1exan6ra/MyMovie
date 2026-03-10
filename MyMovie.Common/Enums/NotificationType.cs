namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Тип уведомлений (из блока настроек "Уведомления")
    /// </summary>
    public enum NotificationType
    {
        /// <summary>
        /// Push-уведомления в приложении
        /// </summary>
        Push = 0,

        /// <summary>
        /// Email-рассылка
        /// </summary>
        Email = 1,

        /// <summary>
        /// Уведомления о выходе новых серий
        /// </summary>
        NewEpisode = 2,

        /// <summary>
        /// Рекомендации
        /// </summary>
        Recommendations = 3,

        /// <summary>
        /// Напоминания (из макета)
        /// </summary>
        Reminders = 4
    }

    public static class NotificationTypeExtensions
    {
        public static string GetDisplayName(this NotificationType type)
        {
            return type switch
            {
                NotificationType.Push => "Push-уведомления",
                NotificationType.Email => "Email-рассылка",
                NotificationType.NewEpisode => "Новые серии",
                NotificationType.Recommendations => "Рекомендации",
                NotificationType.Reminders => "Напоминания",
                _ => "Уведомления"
            };
        }

        public static string GetDescription(this NotificationType type)
        {
            return type switch
            {
                NotificationType.Push => "О новых сериях и рекомендациях",
                NotificationType.Email => "Еженедельный дайджест новинок",
                NotificationType.NewEpisode => "О выходе продолжений",
                NotificationType.Recommendations => "Персональные подборки",
                NotificationType.Reminders => "О выходе из ваших плейлистов",
                _ => ""
            };
        }
    }
}