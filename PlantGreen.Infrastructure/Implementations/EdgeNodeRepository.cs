using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class EdgeNodeRepository(IMongoDatabase _db) : GenericRepository<EdgeNode>(_db, "EdgeNode"), IEdgeNodeRepository
{
    public async Task<EdgeNode?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(e => e.DeviceId == deviceId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
