using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы ContinueWatching
    /// </summary>
    public class ContinueWatchingConfiguration : IEntityTypeConfiguration<ContinueWatching>
    {
        public void Configure(EntityTypeBuilder<ContinueWatching> builder)
        {
            builder.ToTable("ContinueWatching");

            builder.HasKey(c => c.Id);

            builder.Property(c => c.ProgressSeconds)
                .IsRequired();

            builder.Property(c => c.ProgressPercentage)
                .IsRequired()
                .HasPrecision(5, 2);

            builder.Property(c => c.EpisodeTitle)
                .HasMaxLength(255);

            builder.Property(c => c.LastWatched)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(c => new { c.UserId, c.MovieId, c.SeasonNumber, c.EpisodeNumber })
                .IsUnique()
                .HasDatabaseName("IX_ContinueWatching_UserId_MovieId_Season_Episode");

            builder.HasIndex(c => c.UserId)
                .HasDatabaseName("IX_ContinueWatching_UserId");

            builder.HasIndex(c => c.LastWatched)
                .HasDatabaseName("IX_ContinueWatching_LastWatched")
                .IsDescending();
        }
    }
}