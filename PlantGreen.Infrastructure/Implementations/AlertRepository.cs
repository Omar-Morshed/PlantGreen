using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class AlertRepository : GenericRepository<Alert>, IAlertRepository
{
    public AlertRepository(AppDbContext _context) : base(_context)
    {
    }
}
