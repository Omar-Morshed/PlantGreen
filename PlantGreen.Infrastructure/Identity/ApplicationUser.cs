using Microsoft.AspNetCore.Identity;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<int>
{
    public User DomainUser { get; set; } = null!;
}
