using System.Collections.Generic;
using System.Threading.Tasks;
using MyMovie.Common.DTOs;

namespace MyMovie.Common.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса для работы с плейлистами
    /// (соответствует правой панели макета)
    /// </summary>
    public interface IPlaylistService
    {
        /// <summary>
        /// Получить плейлист по ID
        /// </summary>
        Task<PlaylistDto?> GetPlaylistByIdAsync(int id);

        /// <summary>
        /// Получить все плейлисты пользователя
        /// </summary>
        Task<List<PlaylistDto>> GetUserPlaylistsAsync(int userId);

        /// <summary>
        /// Получить избранные плейлисты (для правой панели)
        /// </summary>
        Task<List<PlaylistDto>> GetFavoritePlaylistsAsync(int userId);

        /// <summary>
        /// Создать новый плейлист
        /// </summary>
        Task<PlaylistDto> CreatePlaylistAsync(int userId, string name, string? description, string? icon, bool isPublic);

        /// <summary>
        /// Обновить плейлист
        /// </summary>
        Task<bool> UpdatePlaylistAsync(int playlistId, string name, string? description, string? icon, bool isPublic);

        /// <summary>
        /// Удалить плейлист
        /// </summary>
        Task<bool> DeletePlaylistAsync(int playlistId);

        /// <summary>
        /// Добавить фильм в плейлист
        /// </summary>
        Task<bool> AddMovieToPlaylistAsync(int playlistId, int movieId, string? notes = null);

        /// <summary>
        /// Удалить фильм из плейлиста
        /// </summary>
        Task<bool> RemoveMovieFromPlaylistAsync(int playlistId, int movieId);

        /// <summary>
        /// Переместить фильм в другой плейлист
        /// </summary>
        Task<bool> MoveMovieToPlaylistAsync(int fromPlaylistId, int toPlaylistId, int movieId);

        /// <summary>
        /// Получить содержимое плейлиста
        /// </summary>
        Task<List<PlaylistItemDto>> GetPlaylistItemsAsync(int playlistId, int page = 1, int pageSize = 20);

        /// <summary>
        /// Проверить, есть ли фильм в плейлисте
        /// </summary>
        Task<bool> IsMovieInPlaylistAsync(int playlistId, int movieId);

        /// <summary>
        /// Получить количество фильмов в плейлисте
        /// </summary>
        Task<int> GetPlaylistCountAsync(int playlistId);
    }
}