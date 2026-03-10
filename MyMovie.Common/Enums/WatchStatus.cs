namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Статус просмотра (для истории)
    /// </summary>
    public enum WatchStatus
    {
        /// <summary>
        /// В процессе просмотра
        /// </summary>
        InProgress = 0,

        /// <summary>
        /// Просмотрено полностью
        /// </summary>
        Completed = 1,

        /// <summary>
        /// Брошено (не досмотрено)
        /// </summary>
        Abandoned = 2,

        /// <summary>
        /// Запланировано к просмотру
        /// </summary>
        Planned = 3
    }

    public static class WatchStatusExtensions
    {
        public static string GetDisplayName(this WatchStatus status)
        {
            return status switch
            {
                WatchStatus.InProgress => "Смотрю",
                WatchStatus.Completed => "Просмотрено",
                WatchStatus.Abandoned => "Брошено",
                WatchStatus.Planned => "В планах",
                _ => "Смотрю"
            };
        }

        public static string GetIcon(this WatchStatus status)
        {
            return status switch
            {
                WatchStatus.InProgress => "▶️",
                WatchStatus.Completed => "✅",
                WatchStatus.Abandoned => "⏹️",
                WatchStatus.Planned => "📋",
                _ => "▶️"
            };
        }

        public static string GetColor(this WatchStatus status)
        {
            return status switch
            {
                WatchStatus.InProgress => "#00BFFF", // голубой
                WatchStatus.Completed => "#32CD32",  // зеленый
                WatchStatus.Abandoned => "#9E9E9E",  // серый
                WatchStatus.Planned => "#FFA500",    // оранжевый
                _ => "#00BFFF"
            };
        }
    }
}