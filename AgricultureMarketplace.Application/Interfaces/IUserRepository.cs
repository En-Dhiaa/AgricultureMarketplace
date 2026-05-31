using AgricultureMarketplace.Domain.Entities;

namespace AgricultureMarketplace.Application.Common.Interfaces;

public interface IUserRepository
    : IGenericRepository<User>
{
    Task<User?> GetByEmailAsync(string email);
}