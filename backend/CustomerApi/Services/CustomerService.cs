using CustomerApi.Dtos;
using CustomerApi.Models;
using CustomerApi.Repositories;

namespace CustomerApi.Services;

public class DuplicateException(string message) : Exception(message);

public interface ICustomerService
{
    Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto, string createdBy);
    Task<IEnumerable<CustomerResponseDto>> GetAllAsync();
}

/// <summary>Business logic layer: normalization, duplicate rule, mapping.</summary>
public class CustomerService(ICustomerRepository repo) : ICustomerService
{
    public async Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto, string createdBy)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await repo.EmailExistsAsync(email))
            throw new DuplicateException($"A customer with email '{email}' already exists.");

        var entity = new Customer
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Email = email,
            Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim(),
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = createdBy
        };

        return ToDto(await repo.AddAsync(entity));
    }

    public async Task<IEnumerable<CustomerResponseDto>> GetAllAsync() =>
        (await repo.GetAllAsync()).Select(ToDto);

    private static CustomerResponseDto ToDto(Customer c) =>
        new(c.Id, c.FirstName, c.LastName, c.Email, c.Phone, c.CreatedAtUtc, c.CreatedBy);
}
