using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы Genres
    /// </summary>
    public class GenreConfiguration : IEntityTypeConfiguration<Genre>
    {
        public void Configure(EntityTypeBuilder<Genre> builder)
        {
            builder.ToTable("Genres");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(g => g.TmdbGenreId);

            // Индексы
            builder.HasIndex(g => g.Name)
                .IsUnique()
                .HasDatabaseName("IX_Genres_Name");

            builder.HasIndex(g => g.TmdbGenreId)
                .IsUnique()
                .HasDatabaseName("IX_Genres_TmdbGenreId");

            // Связи
            builder.HasMany(g => g.MovieGenres)
                .WithOne(mg => mg.Genre)
                .HasForeignKey(mg => mg.GenreId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}