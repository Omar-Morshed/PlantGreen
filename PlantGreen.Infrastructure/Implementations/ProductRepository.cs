using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;

namespace PlantGreen.Infrastructure.Implementations;

public class ProductRepository(IMongoDatabase _db) : GenericRepository<Product>(_db, "Product"), IProductRepository
{
}
