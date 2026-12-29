
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankCore.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly BankCoreDbContext _context;

    public TransactionRepository(BankCoreDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Transaction transaction)
    {
        await _context.Transactions.AddAsync(transaction);
    }

    public async Task<List<Transaction>> GetByAccountIdAsync(
        Guid accountId)
    {
        return await _context.Transactions
            .Where(x =>
                x.FromAccountId == accountId ||
                x.ToAccountId == accountId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .ToListAsync();
    }
    public async Task<List<Transaction>> GetByAccountIdAndDateRangeAsync(
    Guid accountId,
    DateTime startDate,
    DateTime endDate)
    {
        return await _context.Transactions
            .Where(x =>
                (x.FromAccountId == accountId ||
                 x.ToAccountId == accountId) &&
                x.CreatedAtUtc >= startDate &&
                x.CreatedAtUtc <= endDate)
            .OrderBy(x => x.CreatedAtUtc)
            .ToListAsync();
    }
}
