namespace MyMovie.Common.Constants
{
    /// <summary>
    /// Сообщения об ошибках
    /// </summary>
    public static class ErrorMessages
    {
        // Общие ошибки
        public const string UnknownError = "Произошла неизвестная ошибка";
        public const string DatabaseError = "Ошибка базы данных";
        public const string NetworkError = "Ошибка сети";
        public const string TimeoutError = "Превышено время ожидания";
        public const string AccessDenied = "Доступ запрещен";

        // Пользователи
        public const string UserNotFound = "Пользователь не найден";
        public const string UserAlreadyExists = "Пользователь с таким email уже существует";
        public const string UsernameAlreadyExists = "Имя пользователя уже занято";
        public const string EmailAlreadyExists = "Email уже зарегистрирован";
        public const string InvalidCredentials = "Неверный email или пароль";
        public const string AccountBlocked = "Аккаунт заблокирован";
        public const string AccountNotActive = "Аккаунт не активирован";

        // Пароли
        public const string InvalidPassword = "Неверный пароль";
        public const string PasswordMismatch = "Пароли не совпадают";
        public const string PasswordTooShort = "Пароль должен быть не менее 6 символов";
        public const string PasswordTooSimple = "Пароль должен содержать заглавные и строчные буквы и цифры";
        public const string SamePassword = "Новый пароль совпадает со старым";

        // Фильмы
        public const string MovieNotFound = "Фильм не найден";
        public const string MovieNotAvailable = "Фильм временно недоступен";
        public const string TmdbApiError = "Ошибка при обращении к TMDB API";
        public const string NoTrailerAvailable = "Трейлер не найден";

        // Плейлисты
        public const string PlaylistNotFound = "Плейлист не найден";
        public const string PlaylistNameExists = "Плейлист с таким именем уже существует";
        public const string PlaylistFull = "Плейлист переполнен";
        public const string MovieAlreadyInPlaylist = "Фильм уже в плейлисте";
        public const string MovieNotInPlaylist = "Фильм не найден в плейлисте";

        // История
        public const string HistoryNotFound = "Запись в истории не найдена";
        public const string CannotClearHistory = "Не удалось очистить историю";

        // Комментарии
        public const string CommentNotFound = "Комментарий не найден";
        public const string CommentTooLong = "Комментарий слишком длинный";
        public const string CommentsLimitReached = "Достигнут лимит комментариев на сегодня";

        // Оценки
        public const string RatingOutOfRange = "Оценка должна быть от 1 до 10";
        public const string AlreadyRated = "Вы уже оценили этот фильм";

        // API
        public const string ApiKeyMissing = "API ключ не найден";
        public const string ApiQuotaExceeded = "Превышен лимит запросов к API";
        public const string ApiInvalidResponse = "Неверный ответ от API";
        public const string ApiConnectionFailed = "Не удалось подключиться к API";

        // Файлы
        public const string FileNotFound = "Файл не найден";
        public const string FileTooLarge = "Файл слишком большой";
        public const string InvalidFileFormat = "Неверный формат файла";
        public const string FileUploadFailed = "Ошибка при загрузке файла";

        // Валидация
        public const string InvalidEmail = "Некорректный email";
        public const string InvalidUsername = "Имя пользователя может содержать только буквы, цифры и _";
        public const string FieldRequired = "Поле обязательно для заполнения";
        public const string InvalidData = "Неверные данные";
    }
}