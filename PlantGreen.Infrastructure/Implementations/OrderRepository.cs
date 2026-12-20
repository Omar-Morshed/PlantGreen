using PlantGreen.Application.Interfaces;
using PlantGreen.Domain.Entities;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class OrderRepository : GenericRepository<Order>, IOrderRepository
{
    public OrderRepository(AppDbContext _context) : base(_context)
    {
    }
}
