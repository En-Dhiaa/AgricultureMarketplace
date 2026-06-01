using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly ICurrentUserService _currentUser;

    public UserController(
        ICurrentUserService currentUser)
    {
        _currentUser = currentUser;
    }

    [Authorize(Roles = "Admin")]
    [HttpGet("profile")]
    public IActionResult Profile()
    {
        return Ok(new
        {
            UserId = _currentUser.UserId,
            Email = _currentUser.Email,
            Role = _currentUser.Role,
            Ip = _currentUser.IpAddress,
            Authenticated = _currentUser.IsAuthenticated
        });
    }


    //[HttpGet("statistics")]
    //public async Task<IActionResult> Statistics()
    //{
    //    return Ok(
    //        await _users.GetStatisticsAsync()
    //    );
    //}

}