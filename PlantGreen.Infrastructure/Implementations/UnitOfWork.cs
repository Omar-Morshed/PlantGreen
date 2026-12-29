using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly IMongoDatabase _db;
    public IFarmRepository FarmRepository { get; private set; }

    public IZoneRepository ZoneRepository { get; private set; }

    public IEdgeNodeRepository EdgeNodeRepository { get; private set; }

    public IProductRepository ProductRepository { get; private set; }

    public IOrderRepository OrderRepository { get; private set; }

    public IZoneTelemetryLogRepository ZoneTelemetryLogRepository { get; private set; }

    public IAlertRepository AlertRepository { get; private set; }

    public UnitOfWork(IMongoDatabase db)
    {
        _db = db;
        FarmRepository = new FarmRepository(_db);
        ZoneRepository = new ZoneRepository(_db);
        EdgeNodeRepository = new EdgeNodeRepository(_db);
        ProductRepository = new ProductRepository(_db);
        OrderRepository = new OrderRepository(_db);
        ZoneTelemetryLogRepository = new ZoneTelemetryLogRepository(_db);
        AlertRepository = new AlertRepository(_db);
    }

    /* public Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _db.Dispose();
    } */
}
