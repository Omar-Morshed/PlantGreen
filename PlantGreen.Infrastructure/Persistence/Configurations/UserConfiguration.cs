using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Identity;

namespace PlantGreen.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasOne<ApplicationUser>()
            .WithOne(appUser => appUser.DomainUser)
            .HasForeignKey<User>()
            .OnDelete(DeleteBehavior.Cascade);

        // Relationships
        // Owner (user) with Farm
        builder.HasMany(u => u.OwnedFarms)
            .WithOne()
            .HasForeignKey(f => f.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);

        // Agronomist (user) with Farm
        builder.HasMany(u => u.SupervisedFarms)
            .WithOne()
            .HasForeignKey(f => f.AgronomistId)
            .OnDelete(DeleteBehavior.Restrict);

        // User with Order
        builder.HasMany(u => u.Orders)
            .WithOne(o => o.Owner)
            .HasForeignKey(o => o.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }

}
