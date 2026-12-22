using CustomerApi.Data;
using CustomerApi.Models;
using Microsoft.EntityFrameworkCore;

namespace CustomerApi.Repositories;

public interface ICustomerRepository
{
    Task<Customer> AddAsync(Customer customer);
    Task<List<Customer>> GetAllAsync();
    Task<bool> EmailExistsAsync(string email);
}

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    public async Task<Customer> AddAsync(Customer customer)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync();   // EF Core -> INSERT into SQL Server
        return customer;
    }

    public Task<List<Customer>> GetAllAsync() =>
        db.Customers.AsNoTracking().OrderByDescending(c => c.Id).ToListAsync();

    public Task<bool> EmailExistsAsync(string email) =>
        db.Customers.AnyAsync(c => c.Email == email);
}

public interface IUserRepository
{
    Task<AppUser?> GetByUsernameAsync(string username);
    Task<AppUser> AddAsync(AppUser user);
}

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<AppUser?> GetByUsernameAsync(string username) =>
        db.Users.FirstOrDefaultAsync(u => u.Username == username);

    public async Task<AppUser> AddAsync(AppUser user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return user;
    }
}
