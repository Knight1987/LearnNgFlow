using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CustomerApi.Dtos;
using CustomerApi.Models;
using CustomerApi.Options;
using CustomerApi.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CustomerApi.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto);
    Task<AuthResponseDto?> LoginAsync(LoginDto dto);
}

public class AuthService(IUserRepository users, IOptions<JwtOptions> jwt) : IAuthService
{
    private readonly PasswordHasher<AppUser> _hasher = new();
    private readonly JwtOptions _jwt = jwt.Value;

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var username = dto.Username.Trim().ToLowerInvariant();
        if (await users.GetByUsernameAsync(username) is not null)
            throw new DuplicateException($"Username '{username}' is already taken.");

        var user = new AppUser { Username = username, CreatedAtUtc = DateTime.UtcNow };
        user.PasswordHash = _hasher.HashPassword(user, dto.Password);
        await users.AddAsync(user);
        return CreateToken(user);
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginDto dto)
    {
        var user = await users.GetByUsernameAsync(dto.Username.Trim().ToLowerInvariant());
        if (user is null) return null;

        var result = _hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
        return result == PasswordVerificationResult.Failed ? null : CreateToken(user);
    }

    private AuthResponseDto CreateToken(AppUser user)
    {
        var expires = DateTime.UtcNow.AddMinutes(_jwt.ExpiryMinutes);
        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        var creds = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key)), SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expires, signingCredentials: creds);
        return new AuthResponseDto(new JwtSecurityTokenHandler().WriteToken(token), user.Username, expires);
    }
}
