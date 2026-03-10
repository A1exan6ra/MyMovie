using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Repositories.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с плейлистами
    /// </summary>
    public interface IPlaylistRepository : IRepository<Playlist>
    {
        /// <summary>
        /// Получить плейлисты пользователя
        /// </summary>
        Task<IEnumerable<Playlist>> GetUserPlaylistsAsync(int userId);

        /// <summary>
        /// Получить плейлист с элементами
        /// </summary>
        Task<Playlist?> GetPlaylistWithItemsAsync(int playlistId);

        /// <summary>
        /// Получить избранные плейлисты (для правой панели)
        /// </summary>
        Task<IEnumerable<Playlist>> GetFavoritePlaylistsAsync(int userId);

        /// <summary>
        /// Проверить, существует ли плейлист с таким именем у пользователя
        /// </summary>
        Task<bool> ExistsByNameAsync(int userId, string name);

        /// <summary>
        /// Получить количество фильмов в плейлисте
        /// </summary>
        Task<int> GetPlaylistItemsCountAsync(int playlistId);

        /// <summary>
        /// Проверить, есть ли фильм в плейлисте
        /// </summary>
        Task<bool> IsMovieInPlaylistAsync(int playlistId, int movieId);
    }
}