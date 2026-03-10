namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Порядок сортировки (для поиска и фильтров)
    /// </summary>
    public enum SortOrder
    {
        /// <summary>
        /// По популярности
        /// </summary>
        Popularity = 0,

        /// <summary>
        /// По рейтингу
        /// </summary>
        Rating = 1,

        /// <summary>
        /// По дате выпуска (новые)
        /// </summary>
        Newest = 2,

        /// <summary>
        /// По дате выпуска (старые)
        /// </summary>
        Oldest = 3,

        /// <summary>
        /// По названию (А-Я)
        /// </summary>
        TitleAsc = 4,

        /// <summary>
        /// По названию (Я-А)
        /// </summary>
        TitleDesc = 5
    }

    public static class SortOrderExtensions
    {
        public static string GetDisplayName(this SortOrder order)
        {
            return order switch
            {
                SortOrder.Popularity => "По популярности",
                SortOrder.Rating => "По рейтингу",
                SortOrder.Newest => "Сначала новые",
                SortOrder.Oldest => "Сначала старые",
                SortOrder.TitleAsc => "По названию (А-Я)",
                SortOrder.TitleDesc => "По названию (Я-А)",
                _ => "По популярности"
            };
        }
    }
}