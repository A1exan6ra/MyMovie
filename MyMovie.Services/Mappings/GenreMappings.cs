using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class GenreMappings
    {
        /// <summary>
        /// Преобразование Genre → GenreDto
        /// </summary>
        public static GenreDto ToDto(this Genre genre)
        {
            if (genre == null) return null;

            return new GenreDto
            {
                Id = genre.Id,
                Name = genre.Name,
                TmdbGenreId = genre.TmdbGenreId
            };
        }

        /// <summary>
        /// Преобразование списка Genre → список GenreDto
        /// </summary>
        public static List<GenreDto> ToDtoList(this IEnumerable<Genre> genres)
        {
            return genres?.Select(g => g.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание Genre из данных TMDB API
        /// </summary>
        public static Genre FromTmdbApi(int tmdbId, string name)
        {
            return new Genre
            {
                Name = name.ToLower(),
                TmdbGenreId = tmdbId
            };
        }
    }
}