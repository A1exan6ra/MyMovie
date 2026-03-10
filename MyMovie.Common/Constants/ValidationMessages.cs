namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Сообщения для валидации
    /// </summary>
    public static class ValidationMessages
    {
        // Обязательные поля
        public const string Required = "Поле {0} обязательно для заполнения";
        public const string RequiredEmail = "Email обязателен";
        public const string RequiredPassword = "Пароль обязателен";
        public const string RequiredUsername = "Имя пользователя обязательно";

        // Длина
        public const string MinLength = "Поле {0} должно быть не менее {1} символов";
        public const string MaxLength = "Поле {0} должно быть не более {1} символов";
        public const string ExactLength = "Поле {0} должно содержать ровно {1} символов";

        // Диапазоны
        public const string Range = "Поле {0} должно быть от {1} до {2}";
        public const string RatingRange = "Оценка должна быть от 1 до 10";
        public const string YearRange = "Год должен быть от 1900 до 2100";

        // Форматы
        public const string InvalidEmail = "Некорректный формат email";
        public const string InvalidUrl = "Некорректный URL";
        public const string InvalidPhone = "Некорректный номер телефона";
        public const string InvalidColor = "Некорректный HEX-цвет";
        public const string InvalidPath = "Некорректный путь к файлу";

        // Пароли
        public const string PasswordComplexity = "Пароль должен содержать заглавные и строчные буквы и цифры";
        public const string PasswordMatch = "Пароли не совпадают";
        public const string PasswordTooWeak = "Слишком слабый пароль";

        // Имена
        public const string UsernameFormat = "Имя пользователя может содержать только буквы, цифры и _";
        public const string NameFormat = "Имя может содержать только буквы, пробелы и дефис";

        // Числа
        public const string MustBePositive = "Значение должно быть положительным";
        public const string MustBeInteger = "Значение должно быть целым числом";
        public const string MustBeDecimal = "Значение должно быть числом";

        // Дата и время
        public const string InvalidDate = "Некорректная дата";
        public const string FutureDate = "Дата должна быть в будущем";
        public const string PastDate = "Дата должна быть в прошлом";
    }
}