using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Implementations;

public class AlertRepository(IMongoDatabase _db) : GenericRepository<Alert>(_db, "Alert"), IAlertRepository
{
}