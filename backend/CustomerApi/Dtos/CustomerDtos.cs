using System.ComponentModel.DataAnnotations;

namespace CustomerApi.Dtos;

public class CreateCustomerDto
{
    [Required, StringLength(50, MinimumLength = 2)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50, MinimumLength = 2)]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [RegularExpression(@"^\+?[0-9\s\-]{7,15}$", ErrorMessage = "Phone must be 7-15 digits.")]
    public string? Phone { get; set; }
}

public record CustomerResponseDto(
    int Id, string FirstName, string LastName, string Email, string? Phone, DateTime CreatedAtUtc, string CreatedBy);
