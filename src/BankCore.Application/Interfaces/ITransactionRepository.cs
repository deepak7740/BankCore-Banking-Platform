
using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);

    Task<List<Transaction>> GetByAccountIdAsync(Guid accountId);
}
