using MongoDB.Driver;
using PlantGreen.Application.Interfaces.Repositories;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class OrderRepository(IMongoDatabase _db) :
    GenericRepository<Order>(_db, "Order"),
    IOrderRepository
{
}
