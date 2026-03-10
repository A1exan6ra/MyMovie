using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.Common.Enums;
using MyMovie.DataAccess.Database;
using MyMovie.DataAccess.Repositories.Interfaces;

namespace MyMovie.DataAccess.Repositories.Implementations
{
    /// <summary>
    /// Репозиторий для работы с жанрами
    /// </summary>
    public class GenreRepository : Repository<Genre>, IGenreRepository
    {
        public GenreRepository(MyMovieDbContext context) : base(context)
        {
        }

        public async Task<Genre?> GetByTmdbIdAsync(int tmdbGenreId)
        {
            return await _dbSet
                .FirstOrDefaultAsync(g => g.TmdbGenreId == tmdbGenreId);
        }

        public async Task<IEnumerable<Genre>> GetMovieGenresAsync(int movieId)
        {
            return await _context.MovieGenres
                .Where(mg => mg.MovieId == movieId)
                .Select(mg => mg.Genre)
                .ToListAsync();
        }

        public async Task<IEnumerable<dynamic>> GetPopularGenresWithCountAsync(int limit = 10)
        {
            var result = await _context.MovieGenres
                .GroupBy(mg => new { mg.GenreId, mg.Genre!.Name })
                .Select(g => new
                {
                    GenreId = g.Key.GenreId,
                    GenreName = g.Key.Name,
                    MovieCount = g.Count()
                })
                .OrderByDescending(g => g.MovieCount)
                .Take(limit)
                .ToListAsync();

            return result;
        }

        public async Task SyncGenresAsync(IEnumerable<Genre> genres)
        {
            foreach (var genre in genres)
            {
                var existing = await GetByTmdbIdAsync(genre.TmdbGenreId ?? 0);
                if (existing == null)
                {
                    await AddAsync(genre);
                }
                else
                {
                    existing.Name = genre.Name;
                    await UpdateAsync(existing);
                }
            }
        }
    }
}