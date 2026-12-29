using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class ZoneRepository(IMongoDatabase _db) : GenericRepository<Zone>(_db, "Zone"), IZoneRepository
{
}
