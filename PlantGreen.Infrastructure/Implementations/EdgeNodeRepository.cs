using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class EdgeNodeRepository : GenericRepository<EdgeNode>, IEdgeNodeRepository
{
    public EdgeNodeRepository(AppDbContext _context) : base(_context)
    {
    }

    public async Task<EdgeNode?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync([deviceId], cancellationToken);
    }
}
