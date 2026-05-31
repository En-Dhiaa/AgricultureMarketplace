using MediatR;

using AgricultureMarketplace.Application.DTOs.Auth;

using AgricultureMarketplace.Application.Features.Auth.Commands;

using AgricultureMarketplace.Application.Interfaces;

namespace AgricultureMarketplace.Application.Features.Auth.Handlers;

public class LoginCommandHandler
    : IRequestHandler<LoginCommand, AuthResponseDto>
{
    private readonly IAuthService _auth;

    public LoginCommandHandler(
        IAuthService auth)
    {
        _auth = auth;
    }

    public async Task<AuthResponseDto> Handle(
        LoginCommand request,
        CancellationToken cancellationToken)
    {
        return await _auth.LoginAsync(
            new LoginDto
            {
                Email = request.Email,
                Password = request.Password
            }
        );
    }
}