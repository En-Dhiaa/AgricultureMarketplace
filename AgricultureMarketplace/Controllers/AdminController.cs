using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AgricultureMarketplace.Application.Interfaces;
using AgricultureMarketplace.Application.DTOs.Users;

namespace AgricultureMarketplace.API.Controllers;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly IUserService _users;

    public AdminUsersController(
        IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(
            await _users.GetAllAsync());
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        return Ok(
            await _users.GetByIdAsync(id));
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        CreateUserDto dto)
    {
        return Ok(
            await _users.CreateAsync(dto));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateUserDto dto)
    {
        await _users.UpdateAsync(id, dto);

        return Ok();
    }

    [HttpPatch("{id}/disable")]
    public async Task<IActionResult> Disable(
        Guid id)
    {
        await _users.DisableAsync(id);

        return Ok();
    }

    [HttpPatch("{id}/enable")]
    public async Task<IActionResult> Enable(
        Guid id)
    {
        await _users.EnableAsync(id);

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(
        Guid id)
    {
        await _users.DeleteAsync(id);

        return Ok();
    }
}