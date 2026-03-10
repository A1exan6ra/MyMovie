namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Тип подписки пользователя
    /// (из правой панели макета - бейдж Premium)
    /// </summary>
    public enum SubscriptionType
    {
        /// <summary>
        /// Бесплатный аккаунт (ограниченный функционал)
        /// </summary>
        Free = 0,

        /// <summary>
        /// Премиум подписка (полный доступ)
        /// </summary>
        Premium = 1,

        /// <summary>
        /// Семейная подписка (несколько пользователей)
        /// </summary>
        Family = 2,

        /// <summary>
        /// Пробный период
        /// </summary>
        Trial = 3
    }

    public static class SubscriptionTypeExtensions
    {
        public static string GetDisplayName(this SubscriptionType type)
        {
            return type switch
            {
                SubscriptionType.Free => "Бесплатный",
                SubscriptionType.Premium => "Premium",
                SubscriptionType.Family => "Семейный",
                SubscriptionType.Trial => "Пробный",
                _ => "Бесплатный"
            };
        }

        public static string GetBadgeColor(this SubscriptionType type)
        {
            return type switch
            {
                SubscriptionType.Free => "#6B6B6B", // серый
                SubscriptionType.Premium => "#00BFFF", // голубой (как в макете)
                SubscriptionType.Family => "#FFA500", // оранжевый
                SubscriptionType.Trial => "#32CD32", // зеленый
                _ => "#6B6B6B"
            };
        }

        public static bool CanWatchHd(this SubscriptionType type)
        {
            return type != SubscriptionType.Free;
        }

        public static bool CanDownload(this SubscriptionType type)
        {
            return type == SubscriptionType.Premium || type == SubscriptionType.Family;
        }
    }
}