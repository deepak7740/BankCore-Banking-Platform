
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankCore.Infrastructure.Repositories;

public class BankAccountRepository : IBankAccountRepository
{
    private readonly BankCoreDbContext _context;

    public BankAccountRepository(BankCoreDbContext context)
    {
        _context = context;
    }

    public async Task<BankAccount?> GetByIdAsync(Guid id)
    {
        return await _context.BankAccounts
            .FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<BankAccount?> GetByAccountNumberAsync(string accountNumber)
    {
        return await _context.BankAccounts
            .FirstOrDefaultAsync(x => x.AccountNumber == accountNumber);
    }

    public async Task<List<BankAccount>> GetByCustomerIdAsync(Guid customerId)
    {
        return await _context.BankAccounts
            .Where(x => x.CustomerId == customerId)
            .ToListAsync();
    }

    public async Task AddAsync(BankAccount account)
    {
        await _context.BankAccounts.AddAsync(account);
        await _context.SaveChangesAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
