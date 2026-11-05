using FoodDeliveryApi.DTOs;
using FoodDeliveryApi.Repositories;
using FoodDeliveryApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;
    private readonly IUserRepository _users;

    public AuthController(
        IAuthService auth,
        IUserRepository users)
    {
        _auth = auth;
        _users = users;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Email) ||
            !dto.Email.Contains('@') ||
            string.IsNullOrWhiteSpace(dto.Password) ||
            dto.Password.Length < 8)
        {
            return BadRequest(
                "Вкажіть коректну пошту та пароль щонайменше з 8 символів.");
        }

        try
        {
            return Ok(await _auth.RegisterAsync(dto));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _auth.LoginAsync(dto);

        return result == null
            ? Unauthorized("Неправильна пошта або пароль.")
            : Ok(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenDto dto)
    {
        var result = await _auth.RefreshAsync(dto);

        return result == null
            ? Unauthorized("Refresh token недійсний або прострочений.")
            : Ok(result);
    }

    [HttpPut("role/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> ChangeRole(
        string userId,
        [FromBody] string role)
    {
        if (role != "User" && role != "Admin")
            return BadRequest("Недопустима роль.");

        var user = await _users.GetByIdAsync(userId);

        if (user is null)
            return NotFound();

        user.Role = role;
        await _users.UpdateAsync(userId, user);

        return NoContent();
    }
}