using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniSupermarket.API.Models;
using MiniSupermarket.API.Security;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(JwtTokenService tokens, IWebHostEnvironment environment) : ControllerBase
{
    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType<LoginResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDto> Login(LoginRequestDto request)
    {
        string username = request.Username.Trim();
        string? role = username switch
        {
            "admin" => "Admin",
            "cashier" => "Cashier",
            _ => null
        };

        // Hai tài khoản theo đề bài chỉ phục vụ môi trường thực hành Development.
        if (!environment.IsDevelopment() || role is null || request.Password != "123456")
        {
            return Unauthorized(new { success = false, message = "Sai tài khoản hoặc mật khẩu." });
        }

        return Ok(new LoginResponseDto(true, tokens.CreateToken(username, role), role));
    }
}
