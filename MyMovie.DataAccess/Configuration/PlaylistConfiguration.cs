using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы Playlists
    /// </summary>
    public class PlaylistConfiguration : IEntityTypeConfiguration<Playlist>
    {
        public void Configure(EntityTypeBuilder<Playlist> builder)
        {
            builder.ToTable("Playlists");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(p => p.Description)
                .HasMaxLength(500);

            builder.Property(p => p.Icon)
                .HasMaxLength(10);

            builder.Property(p => p.IsPublic)
                .HasDefaultValue(false);

            builder.Property(p => p.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(p => p.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(p => new { p.UserId, p.Name })
                .IsUnique()
                .HasDatabaseName("IX_Playlists_UserId_Name");

            builder.HasIndex(p => p.UserId)
                .HasDatabaseName("IX_Playlists_UserId");

            // Связи
            builder.HasMany(p => p.PlaylistItems)
                .WithOne(pi => pi.Playlist)
                .HasForeignKey(pi => pi.PlaylistId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}