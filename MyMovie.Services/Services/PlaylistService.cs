using MyMovie.Common.Interfaces;

namespace MyMovie.Services.Services
{
    public class PlaylistService : IPlaylistService
    {
        private readonly IPlaylistRepository _playlistRepository;
        private readonly IUserRepository _userRepository;

        public PlaylistService(IPlaylistRepository playlistRepository, IUserRepository userRepository)
        {
            _playlistRepository = playlistRepository;
            _userRepository = userRepository;
        }

        public async Task<PlaylistDto?> GetPlaylistByIdAsync(int id)
        {
            var playlist = await _playlistRepository.GetPlaylistWithItemsAsync(id);
            if (playlist == null) return null;

            return await MapToDtoAsync(playlist);
        }

        public async Task<List<PlaylistDto>> GetUserPlaylistsAsync(int userId)
        {
            var playlists = await _playlistRepository.GetUserPlaylistsAsync(userId);
            var result = new List<PlaylistDto>();

            foreach (var playlist in playlists)
            {
                result.Add(await MapToDtoAsync(playlist));
            }

            return result;
        }

        public async Task<List<PlaylistDto>> GetFavoritePlaylistsAsync(int userId)
        {
            var playlists = await _playlistRepository.GetFavoritePlaylistsAsync(userId);
            var result = new List<PlaylistDto>();

            foreach (var playlist in playlists)
            {
                result.Add(new PlaylistDto
                {
                    Id = playlist.Id,
                    Name = playlist.Name,
                    Icon = playlist.Icon,
                    MoviesCount = await _playlistRepository.GetPlaylistItemsCountAsync(playlist.Id)
                });
            }

            return result;
        }

        public async Task<PlaylistDto> CreatePlaylistAsync(int userId, string name, string? description, string? icon, bool isPublic)
        {
            // Проверяем, нет ли уже плейлиста с таким именем
            if (await _playlistRepository.ExistsByNameAsync(userId, name))
                throw new Exception(ErrorMessages.PlaylistNameExists);

            var playlist = new Playlist
            {
                UserId = userId,
                Name = name,
                Description = description,
                Icon = icon,
                IsPublic = isPublic,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var created = await _playlistRepository.AddAsync(playlist);

            return new PlaylistDto
            {
                Id = created.Id,
                UserId = created.UserId,
                Name = created.Name,
                Description = created.Description,
                Icon = created.Icon,
                IsPublic = created.IsPublic,
                CreatedAt = created.CreatedAt,
                MoviesCount = 0
            };
        }

        public async Task<bool> UpdatePlaylistAsync(int playlistId, string name, string? description, string? icon, bool isPublic)
        {
            var playlist = await _playlistRepository.GetByIdAsync(playlistId);
            if (playlist == null) return false;

            playlist.Name = name;
            playlist.Description = description;
            playlist.Icon = icon;
            playlist.IsPublic = isPublic;
            playlist.UpdatedAt = DateTime.UtcNow;

            await _playlistRepository.UpdateAsync(playlist);
            return true;
        }

        public async Task<bool> DeletePlaylistAsync(int playlistId)
        {
            var playlist = await _playlistRepository.GetByIdAsync(playlistId);
            if (playlist == null) return false;

            await _playlistRepository.DeleteAsync(playlist);
            return true;
        }

        public async Task<bool> AddMovieToPlaylistAsync(int playlistId, int movieId, string? notes = null)
        {
            // Проверяем, есть ли уже фильм в плейлисте
            if (await _playlistRepository.IsMovieInPlaylistAsync(playlistId, movieId))
                return false;

            var item = new PlaylistItem
            {
                PlaylistId = playlistId,
                MovieId = movieId,
                Notes = notes,
                AddedAt = DateTime.UtcNow
            };

            // Здесь нужно добавить через PlaylistItemRepository
            // Пока заглушка
            return true;
        }

        public async Task<bool> RemoveMovieFromPlaylistAsync(int playlistId, int movieId)
        {
            // Заглушка
            return true;
        }

        public async Task<bool> MoveMovieToPlaylistAsync(int fromPlaylistId, int toPlaylistId, int movieId)
        {
            await RemoveMovieFromPlaylistAsync(fromPlaylistId, movieId);
            return await AddMovieToPlaylistAsync(toPlaylistId, movieId);
        }

        public async Task<List<PlaylistItemDto>> GetPlaylistItemsAsync(int playlistId, int page = 1, int pageSize = 20)
        {
            // Заглушка
            return new List<PlaylistItemDto>();
        }

        public async Task<bool> IsMovieInPlaylistAsync(int playlistId, int movieId)
        {
            return await _playlistRepository.IsMovieInPlaylistAsync(playlistId, movieId);
        }

        public async Task<int> GetPlaylistCountAsync(int playlistId)
        {
            return await _playlistRepository.GetPlaylistItemsCountAsync(playlistId);
        }

        private async Task<PlaylistDto> MapToDtoAsync(Playlist playlist)
        {
            return new PlaylistDto
            {
                Id = playlist.Id,
                UserId = playlist.UserId,
                Name = playlist.Name,
                Description = playlist.Description,
                Icon = playlist.Icon,
                IsPublic = playlist.IsPublic,
                CreatedAt = playlist.CreatedAt,
                UpdatedAt = playlist.UpdatedAt,
                MoviesCount = await _playlistRepository.GetPlaylistItemsCountAsync(playlist.Id)
            };
        }
    }
}