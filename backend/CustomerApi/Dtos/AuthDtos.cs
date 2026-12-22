using System.ComponentModel.DataAnnotations;

namespace CustomerApi.Dtos;

public class RegisterDto
{
    [Required, StringLength(30, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record AuthResponseDto(string Token, string Username, DateTime ExpiresAtUtc);
