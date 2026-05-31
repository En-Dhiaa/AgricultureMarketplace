using AgricultureMarketplace.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/farmer")]
public class FarmerController : ControllerBase
{
    [Authorize(Roles = Roles.Farmer)]
    [HttpGet("panel")]
    public IActionResult Panel()
    {
        return Ok("Welcome Farmer");
    }
}