using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация связующей таблицы MovieGenres (многие-ко-многим)
    /// </summary>
    public class MovieGenreConfiguration : IEntityTypeConfiguration<MovieGenre>
    {
        public void Configure(EntityTypeBuilder<MovieGenre> builder)
        {
            builder.ToTable("MovieGenres");

            // Составной первичный ключ
            builder.HasKey(mg => new { mg.MovieId, mg.GenreId });

            // Связи уже настроены в Movie и Genre конфигурациях
        }
    }
}