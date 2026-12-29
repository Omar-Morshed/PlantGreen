using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Implementations;

public class ZoneTelemetryLogRepository(IMongoDatabase _db) : 
    GenericRepository<ZoneTelemetryLog>(_db, "TelemetryLog"),
    IZoneTelemetryLogRepository
{
}
