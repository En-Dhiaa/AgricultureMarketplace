using Microsoft.EntityFrameworkCore;

using System.Linq.Expressions;

using AgricultureMarketplace.Application.Common.Interfaces;

using AgricultureMarketplace.Infrastructure.Persistence;

namespace AgricultureMarketplace.Infrastructure.Persistence.Repositories;

public class GenericRepository<T>
    : IGenericRepository<T>
    where T : class
{
    protected readonly AppDbContext _context;

    protected readonly DbSet<T> _dbSet;

    public GenericRepository(
        AppDbContext context)
    {
        _context = context;

        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<List<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<List<T>> FindAsync(
        Expression<Func<T, bool>> expression)
    {
        return await _dbSet
            .Where(expression)
            .ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
}