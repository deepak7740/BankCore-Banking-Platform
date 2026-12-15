
using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface IBankAccountService
{
    Task<BankAccount> CreateAccountAsync(
        string customerNumber,
        string accountType,
        decimal openingBalance);

    Task<List<BankAccount>> GetAccountsByCustomerNumberAsync(
        string customerNumber);
}
