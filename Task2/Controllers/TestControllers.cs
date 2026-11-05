using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodDeliveryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestController : ControllerBase
{
    [AllowAnonymous]
    [HttpGet("public")]
    public IActionResult Public() =>
        Ok("Публічний endpoint.");

    [Authorize]
    [HttpGet("private")]
    public IActionResult Private() =>
        Ok(new
        {
            UserId = User.FindFirstValue(ClaimTypes.NameIdentifier),
            Email = User.FindFirstValue(ClaimTypes.Email),
            Role = User.FindFirstValue(ClaimTypes.Role)
        });

    [Authorize(Roles = "Admin")]
    [HttpGet("admin")]
    public IActionResult Admin() =>
        Ok("Доступ дозволений адміністратору.");
}