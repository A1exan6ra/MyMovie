using System.Text.RegularExpressions;

namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для валидации данных
    /// </summary>
    public static class ValidationHelper
    {
        /// <summary>
        /// Проверка email
        /// </summary>
        public static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Проверка URL
        /// </summary>
        public static bool IsValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }

        /// <summary>
        /// Проверка имени пользователя (только буквы, цифры, _, от 3 до 20)
        /// </summary>
        public static bool IsValidUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            return Regex.IsMatch(username, @"^[a-zA-Z0-9_]{3,20}$");
        }

        /// <summary>
        /// Проверка телефона (Россия)
        /// </summary>
        public static bool IsValidRussianPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            var cleaned = new string(phone.Where(c => char.IsDigit(c)).ToArray());
            return cleaned.Length == 11 && (cleaned.StartsWith("7") || cleaned.StartsWith("8"));
        }

        /// <summary>
        /// Проверка года
        /// </summary>
        public static bool IsValidYear(int? year)
        {
            if (!year.HasValue) return false;
            return year >= 1900 && year <= DateTime.Now.Year + 5;
        }

        /// <summary>
        /// Проверка рейтинга (1-10)
        /// </summary>
        public static bool IsValidRating(int rating)
        {
            return rating >= 1 && rating <= 10;
        }

        /// <summary>
        /// Проверка возраста (0-18)
        /// </summary>
        public static bool IsValidAgeRating(string? ageRating)
        {
            if (string.IsNullOrEmpty(ageRating)) return true;

            var validValues = new[] { "0+", "6+", "12+", "16+", "18+" };
            return validValues.Contains(ageRating);
        }

        /// <summary>
        /// Проверка длины строки
        /// </summary>
        public static bool IsLengthValid(string value, int min, int max)
        {
            if (value == null) return false;
            return value.Length >= min && value.Length <= max;
        }
    }
}
