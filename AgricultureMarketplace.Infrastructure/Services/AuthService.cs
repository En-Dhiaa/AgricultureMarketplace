using AgricultureMarketplace.Application.DTOs.Auth;
using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using AgricultureMarketplace.Domain.Entities;
using AgricultureMarketplace.Domain.Constants;


namespace AgricultureMarketplace.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly JwtService _jwt;

    public AuthService(
        AppDbContext context,
        JwtService jwt)
    {
        _context = context;
        _jwt = jwt;
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            throw new Exception("Email already exists");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),

            Role = Roles.Customer,

            EmailConfirmed = false,

            EmailVerificationToken =
                Guid.NewGuid().ToString(),

            VerificationTokenExpiry =
                DateTime.UtcNow.AddHours(24),

            RefreshToken = GenerateRefreshToken(),

            RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(7)
        };

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = _jwt.GenerateAccessToken(user),
            RefreshToken = user.RefreshToken!
        };

    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (user == null)

            throw new Exception("Invalid email");
        if (!user.EmailConfirmed)
            throw new Exception("Email not confirmed");

        var check = BCrypt.Net.BCrypt.Verify(
            dto.Password,
            user.PasswordHash
        );

        if (!check)
            throw new Exception("Wrong password");

        user.RefreshToken = GenerateRefreshToken();

        user.RefreshTokenExpiry =
            DateTime.UtcNow.AddDays(7);


        await _context.SaveChangesAsync();

        return new AuthResponseDto
        {
            AccessToken = _jwt.GenerateAccessToken(user),
            RefreshToken = user.RefreshToken!
        };
    }
}