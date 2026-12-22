using CustomerApi.Dtos;
using CustomerApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CustomerApi.Controllers;

[ApiController]
[Authorize]   // JWT required
[Route("api/[controller]")]
public class CustomersController(ICustomerService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CustomerResponseDto>>> GetAll() =>
        Ok(await service.GetAllAsync());

    // [ApiController] runs model validation automatically and returns 400 ProblemDetails on failure.
    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create(CreateCustomerDto dto)
    {
        try
        {
            var created = await service.CreateAsync(dto, User.Identity?.Name ?? "unknown");
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);   // 201
        }
        catch (DuplicateException ex)
        {
            return Conflict(new ProblemDetails { Title = "Conflict", Detail = ex.Message, Status = 409 });
        }
    }
}
