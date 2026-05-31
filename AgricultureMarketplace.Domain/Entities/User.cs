namespace AgricultureMarketplace.Domain.Entities;

using AgricultureMarketplace.Domain.Common;

public class User : BaseEntity
{
   

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Customer";

    public bool EmailConfirmed { get; set; }

    public string? EmailVerificationToken { get; set; }

    public DateTime? VerificationTokenExpiry { get; set; }

    public string? RefreshToken { get; set; }

    public DateTime? RefreshTokenExpiry { get; set; }

    public string? VerificationCode { get; set; }

    public DateTime? VerificationCodeExpiry { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime? LastLoginAt { get; set; }

    public string? LastLoginIp { get; set; }

    public string? Provider { get; set; }

    public string? ProviderId { get; set; }
}