using MediatR;

using AgricultureMarketplace.Application.DTOs.Auth;

namespace AgricultureMarketplace.Application.Features.Auth.Commands;

public class LoginCommand : IRequest<AuthResponseDto>
{
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}