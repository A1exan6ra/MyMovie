using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы Movies
    /// </summary>
    public class MovieConfiguration : IEntityTypeConfiguration<Movie>
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("Movies");

            builder.HasKey(m => m.Id);

            builder.Property(m => m.TmdbId)
                .IsRequired();

            builder.Property(m => m.ImdbId)
                .HasMaxLength(20);

            builder.Property(m => m.Title)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(m => m.OriginalTitle)
                .HasMaxLength(255);

            builder.Property(m => m.Description)
                .HasMaxLength(4000);

            builder.Property(m => m.Country)
                .HasMaxLength(100);

            builder.Property(m => m.Director)
                .HasMaxLength(255);

            builder.Property(m => m.Actors)
                .HasMaxLength(2000);

            builder.Property(m => m.PosterUrl)
                .HasMaxLength(500);

            builder.Property(m => m.BackdropUrl)
                .HasMaxLength(500);

            builder.Property(m => m.TrailerUrl)
                .HasMaxLength(500);

            builder.Property(m => m.ContentType)
                .IsRequired()
                .HasMaxLength(20);

            builder.Property(m => m.AgeRating)
                .HasMaxLength(5);

            builder.Property(m => m.Status)
                .HasMaxLength(50);

            builder.Property(m => m.TmdbRating)
                .HasPrecision(3, 1);

            builder.Property(m => m.LastUpdated)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(m => m.TmdbId)
                .HasDatabaseName("IX_Movies_TmdbId");

            builder.HasIndex(m => new { m.TmdbId, m.ContentType })
                .IsUnique()
                .HasDatabaseName("IX_Movies_TmdbId_ContentType");

            builder.HasIndex(m => m.Title)
                .HasDatabaseName("IX_Movies_Title");

            builder.HasIndex(m => m.ReleaseYear)
                .HasDatabaseName("IX_Movies_ReleaseYear");

            builder.HasIndex(m => m.TmdbRating)
                .HasDatabaseName("IX_Movies_TmdbRating");

            builder.HasIndex(m => m.ContentType)
                .HasDatabaseName("IX_Movies_ContentType");

            // Связи
            builder.HasMany(m => m.MovieGenres)
                .WithOne(mg => mg.Movie)
                .HasForeignKey(mg => mg.MovieId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}