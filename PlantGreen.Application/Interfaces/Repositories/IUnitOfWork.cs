namespace PlantGreen.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    public IFarmRepository FarmRepository { get; }
    public IZoneRepository ZoneRepository { get; }
    public IEdgeNodeRepository EdgeNodeRepository { get; }

    public IProductRepository ProductRepository { get; }
    public IOrderRepository OrderRepository { get; }
    public IZoneTelemetryLogRepository ZoneTelemetryLogRepository { get; }
    public IAlertRepository AlertRepository { get; }

    // Task<int> CompleteAsync(CancellationToken cancellationToken = default);
}
