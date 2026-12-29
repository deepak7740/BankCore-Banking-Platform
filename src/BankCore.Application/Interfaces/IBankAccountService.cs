
using BankCore.Domain.Entities;
using BankCore.Application.Models;

namespace BankCore.Application.Interfaces;

public interface IBankAccountService
{
    Task<BankAccount> CreateAccountAsync(
        string customerNumber,
        string accountType,
        decimal openingBalance);

    Task<List<BankAccount>> GetAccountsByCustomerNumberAsync(
        string customerNumber);

    Task<List<Transaction>> GetTransactionHistoryAsync(
    string accountNumber);

    Task<BankAccount> DepositAsync(
        string accountNumber,
        decimal amount);

    Task<BankAccount> WithdrawAsync(
        string accountNumber,
        decimal amount);
    Task<AccountStatementResult> GetAccountStatementAsync(
    string accountNumber,
    DateTime startDate,
    DateTime endDate);
}
