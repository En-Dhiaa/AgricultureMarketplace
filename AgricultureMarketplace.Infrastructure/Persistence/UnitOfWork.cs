using AgricultureMarketplace.Application.Common.Interfaces;

using AgricultureMarketplace.Infrastructure.Persistence.Repositories;

namespace AgricultureMarketplace.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public IUserRepository Users { get; }

    public UnitOfWork(AppDbContext context)
    {
        _context = context;

        Users = new UserRepository(context);
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}