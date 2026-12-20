using Microsoft.EntityFrameworkCore;
using PlantGreen.Application.Interfaces;
using PlantGreen.Infrastructure.Persistence;

namespace PlantGreen.Infrastructure.Implementations;

public class GenericRepository<T>(AppDbContext _context) : IGenericRepository<T> where T : class
{
    protected DbSet<T> _dbSet = _context.Set<T>();
    public async Task AddAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task<IReadOnlyCollection<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet.ToListAsync(cancellationToken);
    }

    public async Task<T?> GetByIdAsync(int Id, CancellationToken cancellationToken = default)
    {
        return await _dbSet.FindAsync([Id], cancellationToken);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }
}
