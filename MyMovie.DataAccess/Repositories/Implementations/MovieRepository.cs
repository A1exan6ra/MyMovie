using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.Common.Enums;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для работы с фильмами
    /// </summary>
    public class MovieRepository : Repository<Movie>, IMovieRepository
    {
        public MovieRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<Movie?> GetByTmdbIdAsync(int tmdbId, ContentType? contentType = null)
        {
            var query = _dbSet.Where(m => m.TmdbId == tmdbId);

            if (contentType.HasValue)
                query = query.Where(m => m.ContentType == contentType.Value.ToString());

            return await query.FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Movie>> SearchByTitleAsync(string searchTerm, int limit = 20)
        {
            return await _dbSet
                .Where(m => EF.Functions.ILike(m.Title, $"%{searchTerm}%") ||
                           EF.Functions.ILike(m.OriginalTitle ?? "", $"%{searchTerm}%"))
                .OrderByDescending(m => m.TmdbRating)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetPopularMoviesAsync(int limit = 20)
        {
            return await _dbSet
                .Where(m => m.ContentType == "Movie")
                .OrderByDescending(m => m.TmdbRating)
                .ThenByDescending(m => m.VoteCount)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByGenreAsync(int genreId, int limit = 20)
        {
            return await _dbSet
                .Where(m => m.MovieGenres.Any(mg => mg.GenreId == genreId))
                .OrderByDescending(m => m.TmdbRating)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<IEnumerable<Movie>> GetMoviesByContentTypeAsync(ContentType contentType, int limit = 20)
        {
            return await _dbSet
                .Where(m => m.ContentType == contentType.ToString())
                .OrderByDescending(m => m.TmdbRating)
                .Take(limit)
                .ToListAsync();
        }

        public async Task<Movie?> GetMovieWithDetailsAsync(int movieId)
        {
            return await _dbSet
                .Include(m => m.MovieGenres)
                    .ThenInclude(mg => mg.Genre)
                .FirstOrDefaultAsync(m => m.Id == movieId);
        }

        public async Task<bool> ExistsByTmdbIdAsync(int tmdbId, ContentType contentType)
        {
            return await _dbSet
                .AnyAsync(m => m.TmdbId == tmdbId && m.ContentType == contentType.ToString());
        }
    }
}