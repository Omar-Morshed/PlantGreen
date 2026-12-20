using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class ZoneTelemetryLogRepository : GenericRepository<ZoneTelemetryLog>, IZoneTelemetryLogRepository
{
    public ZoneTelemetryLogRepository(AppDbContext _context) : base(_context)
    {
    }
}
