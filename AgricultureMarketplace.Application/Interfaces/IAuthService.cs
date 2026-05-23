using AgricultureMarketplace.Application.DTOs.Auth;

namespace AgricultureMarketplace.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}