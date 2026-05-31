using AgricultureMarketplace.Application.Common.Responses;
using AgricultureMarketplace.Application.DTOs.Auth;
using AgricultureMarketplace.Application.Features.Auth.Commands;
using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Infrastructure.Persistence;
using AgricultureMarketplace.Infrastructure.Services;
using MediatR;
using Microsoft.AspNetCore.Components.Forms;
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
    private readonly IMediator _mediator;

    public AuthController(
        IAuthService auth,
        AppDbContext context,
        IMediator mediator,
        JwtService jwt)
    {
        _auth = auth;
        _context = context;
        _jwt = jwt;
        _mediator = mediator;
    }



    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _auth.RegisterAsync(dto);

        return Ok(
            ApiResponse<AuthResponseDto>.SuccessResponse(
                result,
                "User registered successfully"
            )
        );
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginCommand command)
    {
        var result =
            await _mediator.Send(command);

        return Ok(
            ApiResponse<AuthResponseDto>
                .SuccessResponse(
                    result,
                    "Login successful"
                )
        );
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

    [HttpPost("verify-otp")]
    public async Task<IActionResult> VerifyOtp(
    VerifyOtpDto dto)
    {
        var result = await _auth.VerifyOtpAsync(dto);

        if (!result)
            return BadRequest("Invalid or expired code");

        return Ok("Account verified successfully");
    }

    [HttpPost("verify-email")]
    public async Task<IActionResult> VerifyEmail(VerifyEmailDto dto)
    {
        try
        {
            var result = await _auth.VerifyEmailAsync(dto);

            if (!result)
                return BadRequest(
                    ApiResponse<string>.FailResponse(
                        "Invalid or expired code"
                    )
                );

            return Ok(
                ApiResponse<string>.SuccessResponse(
                    "Email verified successfully"
                )
            );
        }
        catch (Exception ex)
        {
            return BadRequest(
                ApiResponse<string>.FailResponse(
                    ex.Message
                )
            );
        }
    }


    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordDto dto)
    {
        var code = await _auth.ForgotPasswordAsync(dto);

        return Ok(
            ApiResponse<string>.SuccessResponse(
                code,
                "OTP sent successfully"
            )
        );
    }

    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordDto dto)
    {
        var result = await _auth.ResetPasswordAsync(dto);

        if (!result)
            return BadRequest(
                ApiResponse<string>.FailResponse(
                    "Invalid or expired code"
                )
            );

        return Ok(
            ApiResponse<string>.SuccessResponse(
                "Password reset successfully"
            )
        );
    }

    

}