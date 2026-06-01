using AgricultureMarketplace.Application.DTOs.Users;
using AgricultureMarketplace.Domain.Entities;
using AgricultureMarketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

public class UserService : IUserService
{
    private readonly AppDbContext _context;

    public UserService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<UserDto>> GetAllAsync()
    {
        return await _context.Users
            .Select(x => new UserDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                EmailConfirmed = x.EmailConfirmed,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<UserDto?> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .Where(x => x.Id == id)
            .Select(x => new UserDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                Role = x.Role,
                EmailConfirmed = x.EmailConfirmed,
                IsActive = x.IsActive,
                CreatedAt = x.CreatedAt
            })
            .FirstOrDefaultAsync();
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            throw new Exception("EMAIL_ALREADY_EXISTS");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role,
            EmailConfirmed = true,
            IsActive = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role,
            EmailConfirmed = true,
            IsActive = true,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task UpdateAsync(Guid id, UpdateUserDto dto)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            throw new Exception("USER_NOT_FOUND");

        user.FullName = dto.FullName;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;

        await _context.SaveChangesAsync();
    }

    public async Task DisableAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            throw new Exception("USER_NOT_FOUND");

        user.IsActive = false;
        await _context.SaveChangesAsync();
    }

    public async Task EnableAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            throw new Exception("USER_NOT_FOUND");

        user.IsActive = true;
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);

        if (user == null)
            throw new Exception("USER_NOT_FOUND");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
    }


    public async Task<UserStatisticsDto>
GetStatisticsAsync()
    {
        return new UserStatisticsDto
        {
            TotalUsers =
                await _context.Users.CountAsync(),

            ActiveUsers =
                await _context.Users
                    .CountAsync(x => x.IsActive),

            DisabledUsers =
                await _context.Users
                    .CountAsync(x => !x.IsActive),

            Admins =
                await _context.Users
                    .CountAsync(x => x.Role == "Admin"),

            Customers =
                await _context.Users
                    .CountAsync(x => x.Role == "Customer")
        };
    }
}