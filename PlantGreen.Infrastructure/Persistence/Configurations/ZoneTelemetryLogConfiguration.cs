using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Persistence.Configurations;

public class ZoneTelemetryLogConfiguration : IEntityTypeConfiguration<ZoneTelemetryLog>
{
    public void Configure(EntityTypeBuilder<ZoneTelemetryLog> builder)
    {
        // 1. Single Primary Key (bigint IDENTITY)
        builder.HasKey(l => l.LogId);

        // 2. Composite Index لتسريع استعلامات الـ History والـ AI حسب المنطقة والوقت
        //لتسريع علميه ال Search اللي الفرونت بيطلبها 
        builder.HasIndex(l => new { l.ZoneId, l.RecordedAt });

        builder.Property(l => l.MoisturePercent).IsRequired();
        builder.Property(l => l.PumpState).IsRequired();
        builder.Property(l => l.RecordedAt).IsRequired();

        builder.HasOne(l => l.Zone)
               .WithMany(z => z.TelemetryLogs)
               .HasForeignKey(l => l.ZoneId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}