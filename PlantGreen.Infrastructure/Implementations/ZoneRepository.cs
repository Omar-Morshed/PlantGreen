using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class ZoneRepository : GenericRepository<Zone>, IZoneRepository
{
    public ZoneRepository(AppDbContext _context) : base(_context)
    {
    }
}
