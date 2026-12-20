/* using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Persistence.Configurations;

public class FarmConfiguration : IEntityTypeConfiguration<Farm>
{
    public void Configure(EntityTypeBuilder<Farm> builder)
    {
        builder.HasKey(f => f.FarmId);
        builder.Property(f => f.Name).HasMaxLength(150).IsRequired();
        builder.Property(f => f.Location).HasMaxLength(250).IsRequired();

        // العلاقة الأولى: صاحب المزرعة (إجباري)
        builder.HasOne(f => f.Owner)
               .WithMany(u => u.OwnedFarms)
               .HasForeignKey(f => f.OwnerId)
               .OnDelete(DeleteBehavior.Restrict);

        // العلاقة التانية: المهندس الزراعي المشرف (اختياري لأن AgronomistId يقبل Null)
        builder.HasOne(f => f.Agronomist)
               .WithMany(u => u.SupervisedFarms)
               .HasForeignKey(f => f.AgronomistId)
               .OnDelete(DeleteBehavior.Restrict);
    }
}
 */