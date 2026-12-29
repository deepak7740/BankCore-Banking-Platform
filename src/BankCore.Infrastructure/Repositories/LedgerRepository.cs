using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Infrastructure.Data;

namespace BankCore.Infrastructure.Repositories;

public class LedgerRepository : ILedgerRepository
{
    private readonly BankCoreDbContext _context;

    public LedgerRepository(BankCoreDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(LedgerEntry entry)
    {
        await _context.LedgerEntries.AddAsync(entry);
    }
}