using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class LoginRequestDto
{
    [Required(ErrorMessage = "Vui lòng nhập tài khoản.")]
    [StringLength(100, ErrorMessage = "Tài khoản không được vượt quá 100 ký tự.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
    [StringLength(128, ErrorMessage = "Mật khẩu không được vượt quá 128 ký tự.")]
    public string Password { get; set; } = string.Empty;
}

public sealed record LoginResponseDto(bool Success, string Token, string Role, string FullName, string Username);
