using PlantGreen.Domain.Entities;
using PlantGreen.Application.Interfaces.Repositories;

namespace PlantGreen.Application.Interfaces.Repositories;

public interface IEdgeNodeRepository : IGenericRepository<EdgeNode>
{
    Task<EdgeNode?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);
}
