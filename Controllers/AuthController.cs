using Microsoft.AspNetCore.Mvc;
using Lab06_Avilcape.DTOs.Auth;
using Lab06_Avilcape.Services;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService _service) : ControllerBase
{
    // público
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequestDTO dto)
    {
        var token = await _service.Login(dto);

        if (token == null)
            return Unauthorized(new { message = "Credenciales incorrectas" });

        return Ok(new { token });
    }
    [Authorize]
    [HttpGet("perfil")]
    public IActionResult Perfil()
    {
        var username = User.Identity?.Name;
        var role = User.FindFirst(ClaimTypes.Role)?.Value;

        return Ok(new
        {
            message = "Usuario autenticado",
            user = username,
            role = role
        });
    }

    [Authorize(Policy = "Authenticated")]
    [HttpGet("auth-only")]
    public IActionResult SoloAutenticados()
    {
        return Ok("Cualquier usuario autenticado puede ver esto");
    }

    [Authorize(Policy = "UserandAdmin")]
    [HttpGet("user")]
    public IActionResult SoloUsuarios()
    {
        return Ok("Usuarios y Admin pueden acceder");
    }
    
    [Authorize(Policy = "Administrator")]
    [HttpGet("admin")]
    public IActionResult SoloAdmin()
    {
        return Ok("Solo ADMIN puede acceder");
    }
}