using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы Users
    /// </summary>
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            // Имя таблицы
            builder.ToTable("Users");

            // Первичный ключ
            builder.HasKey(u => u.Id);

            // Свойства
            builder.Property(u => u.Username)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Email)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            builder.Property(u => u.AvatarUrl)
                .HasMaxLength(500);

            builder.Property(u => u.SubscriptionType)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Free");

            builder.Property(u => u.ThemeMode)
                .HasMaxLength(10)
                .HasDefaultValue("Dark");

            builder.Property(u => u.AccentColor)
                .HasMaxLength(20)
                .HasDefaultValue("#00BFFF");

            // Индексы
            builder.HasIndex(u => u.Username)
                .IsUnique()
                .HasDatabaseName("IX_Users_Username");

            builder.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");

            // Значения по умолчанию
            builder.Property(u => u.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(u => u.IsActive)
                .HasDefaultValue(true);

            builder.Property(u => u.PushNotificationsEnabled)
                .HasDefaultValue(true);

            builder.Property(u => u.EmailDigestEnabled)
                .HasDefaultValue(false);

            builder.Property(u => u.RemindersEnabled)
                .HasDefaultValue(true);

            builder.Property(u => u.AutoSaveHistory)
                .HasDefaultValue(true);

            builder.Property(u => u.TwoFactorEnabled)
                .HasDefaultValue(false);

            // Связи (будут настроены в других конфигурациях)
            builder.HasMany(u => u.Playlists)
                .WithOne(p => p.User)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.WatchHistory)
                .WithOne(w => w.User)
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.ContinueWatching)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}