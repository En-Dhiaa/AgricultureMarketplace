using Microsoft.EntityFrameworkCore;

using AgricultureMarketplace.Domain.Entities;

using AgricultureMarketplace.Application.Common.Interfaces;

namespace AgricultureMarketplace.Infrastructure.Persistence.Repositories;

public class UserRepository
    : GenericRepository<User>,
      IUserRepository
{
    public UserRepository(
        AppDbContext context)
        : base(context)
    {
    }

    public async Task<User?> GetByEmailAsync(
        string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == email
            );
    }
}