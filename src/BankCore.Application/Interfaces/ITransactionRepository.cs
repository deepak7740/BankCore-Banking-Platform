using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<List<Transaction>> GetByAccountIdAsync(Guid accountId);

    Task<List<Transaction>> GetByAccountIdAndDateRangeAsync(
        Guid accountId,
        DateTime startDate,
        DateTime endDate);
}