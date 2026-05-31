using AgricultureMarketplace.Application.DTOs.Auth;

namespace AgricultureMarketplace.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);

    Task<string> ForgotPasswordAsync(
    ForgotPasswordDto dto);

    Task<bool> VerifyEmailAsync(
    VerifyEmailDto dto
);

    Task<bool> ResetPasswordAsync(
        ResetPasswordDto dto
    );
   
    Task<bool> VerifyOtpAsync(
    VerifyOtpDto dto
);
}