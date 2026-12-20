using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Persistence.Configurations;

public class ZoneConfiguration : IEntityTypeConfiguration<Zone>
{
    public void Configure(EntityTypeBuilder<Zone> builder)
    {
        builder.HasKey(z => z.ZoneId);

        builder.Property(z => z.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(z => z.CropType)
            .HasMaxLength(100)
            .IsRequired();

        // منع تكرار نفس قناة الـ MUX (0-15) جوه نفس المزرعة
        builder.HasIndex(z => new { z.FarmId, z.MuxChannel })
               .IsUnique();

        builder.HasOne(z => z.Farm)
               .WithMany(f => f.Zones)
               .HasForeignKey(z => z.FarmId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}