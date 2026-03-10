using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MyMovie.Common.Models;

namespace MyMovie.DataAccess.Configuration
{
    /// <summary>
    /// Конфигурация таблицы TmdbCache
    /// </summary>
    public class TmdbCacheConfiguration : IEntityTypeConfiguration<TmdbCache>
    {
        public void Configure(EntityTypeBuilder<TmdbCache> builder)
        {
            builder.ToTable("TmdbCache");

            builder.HasKey(t => t.Id);

            builder.Property(t => t.Endpoint)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(t => t.RequestParams)
                .HasMaxLength(500);

            builder.Property(t => t.ResponseData)
                .IsRequired()
                .HasColumnType("jsonb"); // PostgreSQL JSON тип

            builder.Property(t => t.CachedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            builder.Property(t => t.ExpiresAt)
                .IsRequired();

            // Индексы
            builder.HasIndex(t => new { t.Endpoint, t.RequestParams })
                .IsUnique()
                .HasDatabaseName("IX_TmdbCache_Endpoint_RequestParams");

            builder.HasIndex(t => t.ExpiresAt)
                .HasDatabaseName("IX_TmdbCache_ExpiresAt");
        }
    }
}