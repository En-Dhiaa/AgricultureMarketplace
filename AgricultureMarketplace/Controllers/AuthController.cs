using AgricultureMarketplace.Application.DTOs.Auth;
using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Infrastructure.Persistence;
using AgricultureMarketplace.Infrastructure.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly AppDbContext _context;
    private readonly JwtService _jwt;

    public AuthController(
        IAuthService auth,
        AppDbContext context,
        JwtService jwt)
    {
        _auth = auth;
        _context = context;
        _jwt = jwt;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);

        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);

        return Ok(result);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(string refreshToken)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.RefreshToken == refreshToken
            );

        if (user == null)
            return Unauthorized("Invalid refresh token");

        if (user.RefreshTokenExpiry < DateTime.UtcNow)
            return Unauthorized("Expired refresh token");

        return Ok(new AuthResponseDto
        {
            AccessToken = _jwt.GenerateAccessToken(user),
            RefreshToken = user.RefreshToken!
        });
    }


    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(string token)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.EmailVerificationToken == token
            );

        if (user == null)
            return BadRequest("Invalid token");

        if (user.VerificationTokenExpiry < DateTime.UtcNow)
            return BadRequest("Token expired");

        user.EmailConfirmed = true;

        user.EmailVerificationToken = null;

        user.VerificationTokenExpiry = null;

        await _context.SaveChangesAsync();

        return Ok("Email verified successfully");
    }

}