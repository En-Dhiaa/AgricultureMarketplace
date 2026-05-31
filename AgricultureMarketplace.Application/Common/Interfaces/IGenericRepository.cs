using System.Linq.Expressions;

namespace AgricultureMarketplace.Application.Common.Interfaces;

public interface IGenericRepository<T>
    where T : class
{
    Task<T?> GetByIdAsync(Guid id);

    Task<List<T>> GetAllAsync();

    Task<List<T>> FindAsync(
        Expression<Func<T, bool>> expression
    );

    Task AddAsync(T entity);

    void Update(T entity);

    void Remove(T entity);
}