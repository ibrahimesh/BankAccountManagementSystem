
using BankApp.Data;
using BankApp.Models;
using Microsoft.EntityFrameworkCore;


namespace BankApp.Services;

public class CustomerService
{
    private readonly BankContext _context;

    public CustomerService(BankContext context)
    {
        _context = context;
    }

    public async Task<Customer> CreateCustomerAsync(string fullName, string nationalId, string email, string phone, DateTime dateOfBirth)
    {
        bool exists = await _context.Customers
            .AnyAsync(c => c.NationalId == nationalId || c.Email == email);

        if (exists)
            throw new InvalidOperationException("A customer with this National ID or Email already exists.");

        var customer = new Customer
        {
            FullName = fullName,
            NationalId = nationalId,
            Email = email,
            Phone = phone,
            DateOfBirth = dateOfBirth
        };

        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        return customer;
    }

    public async Task<Customer?> GetCustomerByIdAsync(int id)
    {
        return await _context.Customers
            .AsNoTracking()
            .Include(c => c.Accounts)
            .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
    }

    public async Task<List<Customer>> SearchByNameAsync(string name)
    {
        return await _context.Customers
            .AsNoTracking()
            .Where(c => !c.IsDeleted && c.FullName.Contains(name))
            .OrderBy(c => c.FullName)
            .ToListAsync();
    }

    public async Task<List<Customer>> GetAllActiveCustomersAsync(int page = 1, int pageSize = 10)
    {
        return await _context.Customers
            .AsNoTracking()
            .Where(c => !c.IsDeleted)
            .OrderBy(c => c.FullName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> CountActiveCustomersAsync()
    {
        return await _context.Customers.CountAsync(c => !c.IsDeleted);
    }

    public async Task UpdateContactInfoAsync(int customerId, string email, string phone)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == customerId && !c.IsDeleted)
            ?? throw new KeyNotFoundException($"Customer with ID {customerId} not found.");

        bool emailTaken = await _context.Customers
            .AnyAsync(c => c.Email == email && c.Id != customerId);

        if (emailTaken)
            throw new InvalidOperationException("This email is already in use.");

        customer.Email = email;
        customer.Phone = phone;
        await _context.SaveChangesAsync();
    }

    public async Task SoftDeleteCustomerAsync(int customerId)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == customerId && !c.IsDeleted)
            ?? throw new KeyNotFoundException($"Customer with ID {customerId} not found.");

        bool hasActiveAccounts = await _context.Accounts
            .AnyAsync(a => a.CustomerId == customerId && a.Status == Models.Enums.AccountStatus.Active);

        if (hasActiveAccounts)
            throw new InvalidOperationException("Cannot delete customer with active accounts. Close all accounts first.");

        customer.IsDeleted = true;
        await _context.SaveChangesAsync();
    }
}