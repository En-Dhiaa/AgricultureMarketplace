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
    private readonly EmailService _email;

    public AuthService(
        AppDbContext context,
        JwtService jwt,
        EmailService email)
    {
        _context = context;
        _jwt = jwt;
        _email = email;
    }

    private string GenerateRefreshToken()
    {
        return Guid.NewGuid().ToString();
    }

    public async Task<bool> VerifyOtpAsync(
    VerifyOtpDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == dto.Email
            );

        if (user == null)
            return false;

        if (user.VerificationCode != dto.Code)
            return false;

        if (user.VerificationCodeExpiry < DateTime.UtcNow)
            return false;

        user.EmailConfirmed = true;

        user.VerificationCode = null;

        user.VerificationCodeExpiry = null;

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<AuthResponseDto> RegisterAsync(
    RegisterDto dto)
    {
        var exists = await _context.Users
            .AnyAsync(x => x.Email == dto.Email);

        if (exists)
            throw new Exception(
                "EMAIL_ALREADY_EXISTS"
            );

        // =========================
        // GENERATE OTP
        // =========================

        var otpCode = new Random()
            .Next(100000, 999999)
            .ToString();

        // =========================
        // CREATE USER
        // =========================

        var user = new User
        {
            FullName = dto.FullName,

            Email = dto.Email,

            PasswordHash = BCrypt.Net.BCrypt
                .HashPassword(dto.Password),

            Role = "Customer",

            EmailConfirmed = false,

            VerificationCode = otpCode,

            VerificationCodeExpiry =
                DateTime.UtcNow.AddMinutes(10),

            RefreshToken =
                GenerateRefreshToken(),

            RefreshTokenExpiry =
                DateTime.UtcNow.AddDays(7),

            CreatedAt =
                DateTime.UtcNow
        };

        // =========================
        // SAVE USER
        // =========================

        _context.Users.Add(user);

        await _context.SaveChangesAsync();

        // =========================
        // SEND EMAIL (don't fail registration if email sending fails)
        // =========================

        try
        {
            await _email.SendVerificationCodeAsync(
                user.Email,
                otpCode
            );
        }
        catch
        {
            // Swallow exceptions from the email service so the user
            // account creation is not rolled back when SMTP fails.
            // In production you should log this exception.
        }

        // =========================
        // RESPONSE
        // =========================

        return new AuthResponseDto
        {
            AccessToken =
                _jwt.GenerateAccessToken(user),

            RefreshToken =
                user.RefreshToken!
        };
    }




    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == dto.Email);

        if (!user.IsActive)
            throw new Exception(
                "ACCOUNT_DISABLED"

            );


        if (user == null)
            //throw new Exception("Invalid email");
            throw new Exception("INVALID_EMAIL");

        if (!user.EmailConfirmed)
            throw new Exception(
     "EMAIL_NOT_VERIFIED"
 );

        var check = BCrypt.Net.BCrypt.Verify(
            dto.Password,
            user.PasswordHash
        );

        if (!check)
            //  throw new Exception("Wrong password");
            throw new Exception("WRONG_PASSWORD");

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




    public async Task<string> ForgotPasswordAsync(
    ForgotPasswordDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == dto.Email
            );

        if (user == null)
            throw new Exception("User not found");

        var otpCode = new Random()
            .Next(100000, 999999)
            .ToString();

        user.VerificationCode = otpCode;

        user.VerificationCodeExpiry =
            DateTime.UtcNow.AddMinutes(10);

        await _context.SaveChangesAsync();

        return otpCode;
    }

    public async Task<bool> ResetPasswordAsync(
    ResetPasswordDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == dto.Email
            );

        if (user == null)
            return false;

        if (user.VerificationCode != dto.Code)
            return false;

        if (user.VerificationCodeExpiry <
            DateTime.UtcNow)
            return false;

        user.PasswordHash =
            BCrypt.Net.BCrypt.HashPassword(
                dto.NewPassword
            );

        user.VerificationCode = null;

        user.VerificationCodeExpiry = null;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> VerifyEmailAsync(
    string email,
    string code)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);

        if (user == null)
            return false;

        if (user.EmailConfirmed)
            return true;

        if (user.VerificationCode != code)
            return false;

        if (user.VerificationCodeExpiry < DateTime.UtcNow)
            return false;

        user.EmailConfirmed = true;

        user.VerificationCode = null;

        user.VerificationCodeExpiry = null;

        await _context.SaveChangesAsync();

        return true;
    }


    public async Task<bool> VerifyEmailAsync(
    VerifyEmailDto dto)
    {
        // =========================
        // FIND USER
        // =========================

        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Email == dto.Email);

        if (user == null)
            throw new Exception(
                "USER_NOT_FOUND"
            );

        // =========================
        // ALREADY VERIFIED
        // =========================

        if (user.EmailConfirmed)
            throw new Exception(
                "EMAIL_ALREADY_VERIFIED"
            );

        // =========================
        // CODE EXISTS
        // =========================

        if (string.IsNullOrEmpty(
            user.VerificationCode))
        {
            throw new Exception(
                "INVALID_CODE"
            );
        }

        // =========================
        // CHECK CODE
        // =========================

        if (user.VerificationCode != dto.Code)
            throw new Exception(
                "INVALID_CODE"
            );

        // =========================
        // CHECK EXPIRY
        // =========================

        if (user.VerificationCodeExpiry
            < DateTime.UtcNow)
        {
            throw new Exception(
                "CODE_EXPIRED"
            );
        }

        // =========================
        // VERIFY EMAIL
        // =========================

        user.EmailConfirmed = true;

        // =========================
        // CLEAR OTP
        // =========================

        user.VerificationCode = null;

        user.VerificationCodeExpiry = null;

        // =========================
        // SAVE
        // =========================

        await _context.SaveChangesAsync();

        return true;
    }

}