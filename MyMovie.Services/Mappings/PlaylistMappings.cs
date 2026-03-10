using MyMovie.Common.Models;
using MyMovie.Common.DTOs;

namespace MyMovie.Services.Mappings
{
    public static class PlaylistMappings
    {
        /// <summary>
        /// Преобразование Playlist → PlaylistDto
        /// </summary>
        public static PlaylistDto ToDto(this Playlist playlist)
        {
            if (playlist == null) return null;

            return new PlaylistDto
            {
                Id = playlist.Id,
                UserId = playlist.UserId,
                UserName = playlist.User?.Username,
                Name = playlist.Name,
                Description = playlist.Description,
                Icon = playlist.Icon,
                IsPublic = playlist.IsPublic,
                CreatedAt = playlist.CreatedAt,
                UpdatedAt = playlist.UpdatedAt
            };
        }

        /// <summary>
        /// Преобразование Playlist → PlaylistDto с количеством фильмов
        /// </summary>
        public static async Task<PlaylistDto> ToDtoWithCountAsync(this Playlist playlist, IPlaylistRepository repository)
        {
            if (playlist == null) return null;

            var dto = playlist.ToDto();
            dto.MoviesCount = await repository.GetPlaylistItemsCountAsync(playlist.Id);
            return dto;
        }

        /// <summary>
        /// Преобразование списка Playlist → список PlaylistDto
        /// </summary>
        public static List<PlaylistDto> ToDtoList(this IEnumerable<Playlist> playlists)
        {
            return playlists?.Select(p => p.ToDto()).ToList() ?? new();
        }

        /// <summary>
        /// Создание Playlist из запроса
        /// </summary>
        public static Playlist FromCreateRequest(int userId, string name, string? description, string? icon, bool isPublic)
        {
            return new Playlist
            {
                UserId = userId,
                Name = name,
                Description = description,
                Icon = icon,
                IsPublic = isPublic,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}