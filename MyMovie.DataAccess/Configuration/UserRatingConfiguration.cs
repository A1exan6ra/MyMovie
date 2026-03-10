using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы UserRatings
    /// </summary>
    public class UserRatingConfiguration : IEntityTypeConfiguration<UserRating>
    {
        public void Configure(EntityTypeBuilder<UserRating> builder)
        {
            builder.ToTable("UserRatings");

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Rating)
                .IsRequired();

            builder.Property(r => r.Review)
                .HasMaxLength(1000);

            builder.Property(r => r.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(r => r.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы
            builder.HasIndex(r => new { r.UserId, r.MovieId })
                .IsUnique()
                .HasDatabaseName("IX_UserRatings_UserId_MovieId");

            builder.HasIndex(r => r.UserId)
                .HasDatabaseName("IX_UserRatings_UserId");

            builder.HasIndex(r => r.MovieId)
                .HasDatabaseName("IX_UserRatings_MovieId");
        }
    }
}