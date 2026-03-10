namespace MyMovie.Services.Helpers
{
    /// <summary>
    /// Помощник для работы с файлами
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Получить безопасное имя файла (удалить недопустимые символы)
        /// </summary>
        public static string GetSafeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "file";

            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Join("_", fileName.Split(invalidChars, StringSplitOptions.RemoveEmptyEntries));
        }

        /// <summary>
        /// Получить размер файла в человекочитаемом формате
        /// </summary>
        public static string GetFileSizeDisplay(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len = len / 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        /// <summary>
        /// Проверка, является ли файл изображением
        /// </summary>
        public static bool IsImageFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return extension == ".jpg" || extension == ".jpeg" ||
                   extension == ".png" || extension == ".gif" ||
                   extension == ".bmp" || extension == ".webp";
        }

        /// <summary>
        /// Проверка, является ли файл видео
        /// </summary>
        public static bool IsVideoFile(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLower();
            return extension == ".mp4" || extension == ".avi" ||
                   extension == ".mkv" || extension == ".mov" ||
                   extension == ".wmv" || extension == ".flv";
        }

        /// <summary>
        /// Создать уникальное имя файла
        /// </summary>
        public static string GetUniqueFileName(string directory, string fileName)
        {
            var safeName = GetSafeFileName(fileName);
            var path = Path.Combine(directory, safeName);
            var counter = 1;

            while (File.Exists(path))
            {
                var nameWithoutExt = Path.GetFileNameWithoutExtension(safeName);
                var ext = Path.GetExtension(safeName);
                var newName = $"{nameWithoutExt}_{counter}{ext}";
                path = Path.Combine(directory, newName);
                counter++;
            }

            return path;
        }

        /// <summary>
        /// Проверить, существует ли путь, и создать если нет
        /// </summary>
        public static void EnsureDirectoryExists(string path)
        {
            var directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}