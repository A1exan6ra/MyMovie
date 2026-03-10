using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MyMovie.DataAccess.Database
{
    /// <summary>
    /// Фабрика для создания DbContext во время миграций
    /// </summary>
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MyMovieDbContext>
    {
        public MyMovieDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<MyMovieDbContext>();

            // Строка подключения для миграций
            optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=MyM;Username=postgres;Password=123");

            return new MyMovieDbContext(optionsBuilder.Options);
        }
    }
}