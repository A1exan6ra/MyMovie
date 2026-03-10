using System.ComponentModel.DataAnnotations;

namespace MyMovie.Common.Enums
{
    /// <summary>
    /// Тип контента (соответствует вкладкам в макете)
    /// </summary>
    public enum ContentType
    {
        [Display(Name = "Кинофильмы")]
        Movie = 1,

        [Display(Name = "Телесериалы")]
        Series = 2,

        [Display(Name = "Мультфильмы")]
        Cartoon = 3,

        [Display(Name = "Аниме")]
        Anime = 4,

        [Display(Name = "Документальное")]
        Documentary = 5,

        [Display(Name = "ТВ-шоу")]
        TvShow = 6
    }

    /// <summary>
    /// Методы расширения для ContentType
    /// </summary>
    public static class ContentTypeExtensions
    {
        public static string GetDisplayName(this ContentType type)
        {
            return type switch
            {
                ContentType.Movie => "Кинофильмы",
                ContentType.Series => "Телесериалы",
                ContentType.Cartoon => "Мультфильмы",
                ContentType.Anime => "Аниме",
                ContentType.Documentary => "Документальное",
                ContentType.TvShow => "ТВ-шоу",
                _ => "Неизвестно"
            };
        }

        /// <summary>
        /// Получить иконку для типа контента (для UI)
        /// </summary>
        public static string GetIcon(this ContentType type)
        {
            return type switch
            {
                ContentType.Movie => "🎬",
                ContentType.Series => "📺",
                ContentType.Cartoon => "🐭",
                ContentType.Anime => "🗾",
                ContentType.Documentary => "📽️",
                ContentType.TvShow => "📡",
                _ => "🎬"
            };
        }

        /// <summary>
        /// Преобразовать строку из TMDB API в ContentType
        /// </summary>
        public static ContentType FromTmdbString(string? tmdbType)
        {
            return tmdbType?.ToLower() switch
            {
                "movie" => ContentType.Movie,
                "tv" => ContentType.Series,
                "cartoon" => ContentType.Cartoon,
                "anime" => ContentType.Anime,
                "documentary" => ContentType.Documentary,
                "tv_show" => ContentType.TvShow,
                _ => ContentType.Movie
            };
        }
    }
}