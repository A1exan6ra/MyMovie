using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы WatchHistory
    /// </summary>
    public class WatchHistoryConfiguration : IEntityTypeConfiguration<WatchHistory>
    {
        public void Configure(EntityTypeBuilder<WatchHistory> builder)
        {
            builder.ToTable("WatchHistory");

            builder.HasKey(w => w.Id);

            builder.Property(w => w.ProgressSeconds)
                .HasDefaultValue(0);

            builder.Property(w => w.ProgressPercentage)
                .HasPrecision(5, 2)
                .HasDefaultValue(0);

            builder.Property(w => w.IsCompleted)
                .HasDefaultValue(false);

            builder.Property(w => w.DeviceInfo)
                .HasMaxLength(255);

            builder.Property(w => w.WatchedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(w => new { w.UserId, w.MovieId, w.WatchedAt })
                .IsUnique()
                .HasDatabaseName("IX_WatchHistory_UserId_MovieId_WatchedAt");

            builder.HasIndex(w => w.UserId)
                .HasDatabaseName("IX_WatchHistory_UserId");

            builder.HasIndex(w => w.WatchedAt)
                .HasDatabaseName("IX_WatchHistory_WatchedAt")
                .IsDescending();
        }
    }
}