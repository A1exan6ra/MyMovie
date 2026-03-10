using Microsoft.EntityFrameworkCore;
using MyMovie.Common.Models;
using MyMovie.DataAccess.Seeds;

namespace MyMovie.DataAccess.Database
{
    public class MyMovieDbContext : DbContext
    {
        public MyMovieDbContext(DbContextOptions<MyMovieDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Genre> Genres { get; set; }
        public DbSet<MovieGenre> MovieGenres { get; set; }
        public DbSet<Playlist> Playlists { get; set; }
        public DbSet<PlaylistItem> PlaylistItems { get; set; }
        public DbSet<WatchHistory> WatchHistory { get; set; }
        public DbSet<ContinueWatching> ContinueWatching { get; set; }
        public DbSet<UserRating> UserRatings { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<TmdbCache> TmdbCache { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Применение конфигураций из папки Configuration
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyMovieDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }

        public async Task SeedAsync()
        {
            try
            {
                // Убедимся, что база создана
                await Database.EnsureCreatedAsync();

                // Заполняем тестовыми данными
                await Seeds.DatabaseSeeder.SeedAsync(this);

                Console.WriteLine("✅ База данных успешно заполнена тестовыми данными!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Ошибка при заполнении базы: {ex.Message}");
                throw; // пробрасываем ошибку дальше
            }
        }
    }
}