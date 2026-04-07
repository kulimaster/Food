using Food.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Food.Infrastructure.Persistence.Configurations;

public class DailyLogEntryConfiguration : IEntityTypeConfiguration<DailyLogEntry>
{
    public void Configure(EntityTypeBuilder<DailyLogEntry> builder)
    {
        builder.ToTable("daily_log_entries");

        builder.HasKey(d => d.Id);

        builder.Property(d => d.LogDate)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(d => d.CreatedAt)
            .IsRequired();

        builder.HasOne(d => d.Item)
            .WithMany()
            .HasForeignKey(d => d.ItemId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(d => new { d.ItemId, d.LogDate });
    }
}

