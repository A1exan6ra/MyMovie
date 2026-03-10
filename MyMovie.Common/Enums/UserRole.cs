namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Роль пользователя в системе
    /// </summary>
    public enum UserRole
    {
        /// <summary>
        /// Обычный пользователь
        /// </summary>
        User = 0,

        /// <summary>
        /// Модератор (может управлять контентом)
        /// </summary>
        Moderator = 1,

        /// <summary>
        /// Администратор (полный доступ)
        /// </summary>
        Admin = 2
    }

    public static class UserRoleExtensions
    {
        public static string GetDisplayName(this UserRole role)
        {
            return role switch
            {
                UserRole.User => "Пользователь",
                UserRole.Moderator => "Модератор",
                UserRole.Admin => "Администратор",
                _ => "Пользователь"
            };
        }

        public static bool CanManageUsers(this UserRole role)
        {
            return role == UserRole.Admin;
        }

        public static bool CanManageContent(this UserRole role)
        {
            return role == UserRole.Moderator || role == UserRole.Admin;
        }
    }
}