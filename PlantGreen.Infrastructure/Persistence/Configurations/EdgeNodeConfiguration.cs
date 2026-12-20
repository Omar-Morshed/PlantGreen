using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Persistence.Configurations;

public class EdgeNodeConfiguration : IEntityTypeConfiguration<EdgeNode>
{
       public void Configure(EntityTypeBuilder<EdgeNode> builder)
       {
              // Single Primary Key
              builder.HasKey(n => n.DeviceId);

              builder.Property(n => n.DeviceId)
                     .HasMaxLength(64)
                     .IsRequired();

              builder.Property(n => n.FirmwareVersion)
                     .HasMaxLength(32)
                     .IsRequired();

              builder.HasOne(n => n.Farm)
                     .WithMany(f => f.EdgeNodes)
                     .HasForeignKey(n => n.FarmId)
                     .OnDelete(DeleteBehavior.Cascade);
       }
}
