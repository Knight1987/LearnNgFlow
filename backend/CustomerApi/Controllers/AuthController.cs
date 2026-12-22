using CustomerApi.Dtos;
using CustomerApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register(RegisterDto dto)
    {
        try { return Ok(await auth.RegisterAsync(dto)); }
        catch (DuplicateException ex) { return Conflict(new ProblemDetails { Title = "Conflict", Detail = ex.Message, Status = 409 }); }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var result = await auth.LoginAsync(dto);
        return result is null
            ? Unauthorized(new ProblemDetails { Title = "Unauthorized", Detail = "Invalid username or password.", Status = 401 })
            : Ok(result);
    }
}
