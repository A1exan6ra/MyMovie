using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы PlaylistItems
    /// </summary>
    public class PlaylistItemConfiguration : IEntityTypeConfiguration<PlaylistItem>
    {
        public void Configure(EntityTypeBuilder<PlaylistItem> builder)
        {
            builder.ToTable("PlaylistItems");

            builder.HasKey(pi => pi.Id);

            builder.Property(pi => pi.Notes)
                .HasMaxLength(500);

            builder.Property(pi => pi.UserRating)
                .HasDefaultValue(null);

            builder.Property(pi => pi.AddedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(pi => new { pi.PlaylistId, pi.MovieId })
                .IsUnique()
                .HasDatabaseName("IX_PlaylistItems_PlaylistId_MovieId");

            builder.HasIndex(pi => pi.PlaylistId)
                .HasDatabaseName("IX_PlaylistItems_PlaylistId");

            builder.HasIndex(pi => pi.MovieId)
                .HasDatabaseName("IX_PlaylistItems_MovieId");
        }
    }
}