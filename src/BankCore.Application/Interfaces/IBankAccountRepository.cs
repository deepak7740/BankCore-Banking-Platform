
using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface IBankAccountRepository
{
    Task<BankAccount?> GetByIdAsync(Guid id);

    Task<BankAccount?> GetByAccountNumberAsync(string accountNumber);

    Task<List<BankAccount>> GetByCustomerIdAsync(Guid customerId);

    Task AddAsync(BankAccount account);
    Task SaveChangesAsync();
}
