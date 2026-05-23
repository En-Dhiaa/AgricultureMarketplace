using AgricultureMarketplace.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace AgricultureMarketplace.Infrastructure.Services;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(
        IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var value = _httpContextAccessor
                .HttpContext?
                .User?
                .FindFirst(ClaimTypes.NameIdentifier)?
                .Value;

            if (string.IsNullOrEmpty(value))
                return null;

            return Guid.Parse(value);
        }
    }

    public string? Email =>
        _httpContextAccessor
            .HttpContext?
            .User?
            .FindFirst(ClaimTypes.Email)?
            .Value;

    public string? Role =>
        _httpContextAccessor
            .HttpContext?
            .User?
            .FindFirst(ClaimTypes.Role)?
            .Value;

    public string? IpAddress =>
        _httpContextAccessor
            .HttpContext?
            .Connection?
            .RemoteIpAddress?
            .ToString();

    public bool IsAuthenticated =>
        _httpContextAccessor
            .HttpContext?
            .User?
            .Identity?
            .IsAuthenticated ?? false;
}