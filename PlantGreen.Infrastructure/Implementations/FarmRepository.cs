using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class FarmRepository(IMongoDatabase _db) : GenericRepository<Farm>(_db, "Farm"), IFarmRepository
{
}
