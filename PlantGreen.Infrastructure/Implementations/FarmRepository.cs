using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class FarmRepository : GenericRepository<Farm>, IFarmRepository
{
    public FarmRepository(AppDbContext _context) : base(_context)
    {
    }
}
