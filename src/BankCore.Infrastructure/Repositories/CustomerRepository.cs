
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankCore.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly BankCoreDbContext _context;

    public CustomerRepository(BankCoreDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<Customer?> GetByCustomerNumberAsync(string customerNumber)
    {
        return await _context.Customers
            .FirstOrDefaultAsync(x => x.CustomerNumber == customerNumber);
    }

    public async Task AddAsync(Customer customer)
    {
        await _context.Customers.AddAsync(customer);
        await _context.SaveChangesAsync();
    }
}
