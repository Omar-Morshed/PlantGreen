using PlantGreen.Application.Interfaces;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;
    public IFarmRepository FarmRepository { get; private set; }

    public IZoneRepository ZoneRepository { get; private set; }

    public IEdgeNodeRepository EdgeNodeRepository { get; private set; }

    public IProductRepository ProductRepository { get; private set; }

    public IOrderRepository OrderRepository { get; private set; }

    public IZoneTelemetryLogRepository ZoneTelemetryLogRepository { get; private set; }

    public IAlertRepository AlertRepository { get; private set; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        FarmRepository = new FarmRepository(context);
        ZoneRepository = new ZoneRepository(context);
        EdgeNodeRepository = new EdgeNodeRepository(context);
        ProductRepository = new ProductRepository(context);
        OrderRepository = new OrderRepository(context);
        ZoneTelemetryLogRepository = new ZoneTelemetryLogRepository(context);
        AlertRepository = new AlertRepository(context);
    }

    public Task<int> CompleteAsync(CancellationToken cancellationToken = default)
    {
        return _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
