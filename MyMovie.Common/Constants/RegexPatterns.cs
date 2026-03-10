namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Регулярные выражения для валидации
    /// </summary>
    public static class RegexPatterns
    {
        /// <summary>
        /// Email: name@domain.com
        /// </summary>
        public const string Email = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

        /// <summary>
        /// Имя пользователя: только буквы, цифры, _, от 3 до 20 символов
        /// </summary>
        public const string Username = @"^[a-zA-Z0-9_]{3,20}$";

        /// <summary>
        /// Русское имя: буквы, пробелы, дефис
        /// </summary>
        public const string RussianName = @"^[а-яА-ЯёЁ\s-]{2,50}$";

        /// <summary>
        /// Пароль: минимум 6 символов, хотя бы 1 заглавная, 1 строчная, 1 цифра
        /// </summary>
        public const string StrongPassword = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).{6,}$";

        /// <summary>
        /// URL: http:// или https://
        /// </summary>
        public const string Url = @"^https?:\/\/[\w\-]+(\.[\w\-]+)+[/#?]?.*$";

        /// <summary>
        /// YouTube URL
        /// </summary>
        public const string YouTubeUrl = @"^(https?:\/\/)?(www\.)?(youtube\.com|youtu\.be)\/.+$";

        /// <summary>
        /// Только цифры
        /// </summary>
        public const string OnlyNumbers = @"^\d+$";

        /// <summary>
        /// Только буквы (русские и английские)
        /// </summary>
        public const string OnlyLetters = @"^[a-zA-Zа-яА-ЯёЁ]+$";

        /// <summary>
        /// Год: от 1900 до 2100
        /// </summary>
        public const string Year = @"^(19|20)\d{2}$";

        /// <summary>
        /// HEX цвет: #RGB или #RRGGBB
        /// </summary>
        public const string HexColor = @"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$";

        /// <summary>
        /// Путь к файлу Windows
        /// </summary>
        public const string WindowsPath = @"^[a-zA-Z]:\\(?:[^\\/:*?""<>|\r\n]+\\)*[^\\/:*?""<>|\r\n]*$";

        /// <summary>
        /// Телефон: +7 (999) 999-99-99
        /// </summary>
        public const string RussianPhone = @"^\+7\s?\(?\d{3}\)?\s?\d{3}\-?\d{2}\-?\d{2}$";
    }
}