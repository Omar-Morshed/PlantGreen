using PlantGreen.Domain.Entities;

namespace PlantGreen.Application.Interfaces;

public interface IEdgeNodeRepository : IGenericRepository<EdgeNode>
{
    Task<EdgeNode?> GetByDeviceIdAsync(string deviceId, CancellationToken cancellationToken = default);
}
