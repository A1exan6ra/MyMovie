using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для работы с плейлистами
    /// </summary>
    public class PlaylistRepository : Repository<Playlist>, IPlaylistRepository
    {
        public PlaylistRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Playlist>> GetUserPlaylistsAsync(int userId)
        {
            return await _dbSet
                .Where(p => p.UserId == userId)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Playlist?> GetPlaylistWithItemsAsync(int playlistId)
        {
            return await _dbSet
                .Include(p => p.PlaylistItems)
                    .ThenInclude(pi => pi.Movie)
                .FirstOrDefaultAsync(p => p.Id == playlistId);
        }

        public async Task<IEnumerable<Playlist>> GetFavoritePlaylistsAsync(int userId)
        {
            // Избранные плейлисты - те, которые помечены иконками или публичные
            return await _dbSet
                .Where(p => p.UserId == userId &&
                       (p.Icon == "❤️" || p.Icon == "⭐" || p.Icon == "🏆" || p.IsPublic))
                .Take(3)
                .ToListAsync();
        }

        public async Task<bool> ExistsByNameAsync(int userId, string name)
        {
            return await _dbSet
                .AnyAsync(p => p.UserId == userId && p.Name == name);
        }

        public async Task<int> GetPlaylistItemsCountAsync(int playlistId)
        {
            return await _context.PlaylistItems
                .CountAsync(pi => pi.PlaylistId == playlistId);
        }

        public async Task<bool> IsMovieInPlaylistAsync(int playlistId, int movieId)
        {
            return await _context.PlaylistItems
                .AnyAsync(pi => pi.PlaylistId == playlistId && pi.MovieId == movieId);
        }
    }
}