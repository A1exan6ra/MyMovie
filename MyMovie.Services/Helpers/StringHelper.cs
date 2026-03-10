using System.Text;
using System.Text.RegularExpressions;

namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы со строками
    /// </summary>
    public static class StringHelper
    {
        /// <summary>
        /// Обрезать строку до указанной длины с добавлением "..."
        /// </summary>
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value.Substring(0, maxLength) + "...";
        }

        /// <summary>
        /// Проверка на null или пустую строку
        /// </summary>
        public static bool IsNullOrEmpty(this string value)
        {
            return string.IsNullOrEmpty(value);
        }

        /// <summary>
        /// Проверка на null или пробелы
        /// </summary>
        public static bool IsNullOrWhiteSpace(this string value)
        {
            return string.IsNullOrWhiteSpace(value);
        }

        /// <summary>
        /// Удалить лишние пробелы
        /// </summary>
        public static string NormalizeSpaces(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return value;
            return Regex.Replace(value.Trim(), @"\s+", " ");
        }

        /// <summary>
        /// Транслитерация (кириллица → латиница)
        /// </summary>
        public static string Transliterate(this string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return text;

            var map = new Dictionary<char, string>
            {
                {'а', "a"}, {'б', "b"}, {'в', "v"}, {'г', "g"}, {'д', "d"},
                {'е', "e"}, {'ё', "yo"}, {'ж', "zh"}, {'з', "z"}, {'и', "i"},
                {'й', "y"}, {'к', "k"}, {'л', "l"}, {'м', "m"}, {'н', "n"},
                {'о', "o"}, {'п', "p"}, {'р', "r"}, {'с', "s"}, {'т', "t"},
                {'у', "u"}, {'ф', "f"}, {'х', "kh"}, {'ц', "ts"}, {'ч', "ch"},
                {'ш', "sh"}, {'щ', "sch"}, {'ъ', ""}, {'ы', "y"}, {'ь', ""},
                {'э', "e"}, {'ю', "yu"}, {'я', "ya"}
            };

            var result = new StringBuilder();
            foreach (char c in text.ToLower())
            {
                if (map.ContainsKey(c))
                    result.Append(map[c]);
                else if (char.IsLetterOrDigit(c) || c == ' ' || c == '-')
                    result.Append(c);
            }

            return result.ToString().Replace(' ', '-');
        }

        /// <summary>
        /// Генерация slug для URL (например, "Матрица" → "matritsa")
        /// </summary>
        public static string ToSlug(this string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return "";

            return value
                .ToLower()
                .Transliterate()
                .Replace("---", "-")
                .Replace("--", "-")
                .Trim('-');
        }

        /// <summary>
        /// Извлечение чисел из строки
        /// </summary>
        public static string ExtractNumbers(this string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            return new string(value.Where(char.IsDigit).ToArray());
        }

        /// <summary>
        /// Первая буква заглавная
        /// </summary>
        public static string FirstCharToUpper(this string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return char.ToUpper(value[0]) + value.Substring(1);
        }

        /// <summary>
        /// Первая буква строчная
        /// </summary>
        public static string FirstCharToLower(this string value)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return char.ToLower(value[0]) + value.Substring(1);
        }
    }
}