
using System.Security.Cryptography;
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Application.Models;

namespace BankCore.Application.Services;

public class BankAccountService : IBankAccountService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IBankAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;


    public BankAccountService(
    ICustomerRepository customerRepository,
    IBankAccountRepository accountRepository,
    ITransactionRepository transactionRepository)
    {
        _customerRepository = customerRepository;
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
    }

    public async Task<BankAccount> CreateAccountAsync(
        string customerNumber,
        string accountType,
        decimal openingBalance)
    {
        // Find the customer
        var customer = await _customerRepository
            .GetByCustomerNumberAsync(customerNumber);

        if (customer == null)
        {
            throw new InvalidOperationException(
                "Customer not found.");
        }

        // Generate a unique account number
        string accountNumber;

        do
        {
            accountNumber = "10" +
                RandomNumberGenerator.GetInt32(
                    100000000, 999999999);
        }
        while (await _accountRepository
            .GetByAccountNumberAsync(accountNumber) != null);

        // Create the account
        var account = new BankAccount(
            accountNumber,
            customer.Id,
            accountType,
            openingBalance);

        // Save to database
        await _accountRepository.AddAsync(account);

        return account;
    }

    public async Task<List<BankAccount>>
        GetAccountsByCustomerNumberAsync(string customerNumber)
    {
        var customer = await _customerRepository
            .GetByCustomerNumberAsync(customerNumber);

        if (customer == null)
        {
            throw new InvalidOperationException(
                "Customer not found.");
        }

        return await _accountRepository
            .GetByCustomerIdAsync(customer.Id);
    }




    public async Task<BankAccount> DepositAsync(
        string accountNumber,
        decimal amount)
    {
        var account = await _accountRepository
            .GetByAccountNumberAsync(accountNumber);

        if (account == null)
            throw new InvalidOperationException("Account not found.");

        account.Deposit(amount);

        var transaction = new Transaction(
            $"TXN-{Guid.NewGuid():N}",
            account.Id,
            amount,
            "Deposit");

        transaction.MarkCompleted();

        await _transactionRepository.AddAsync(transaction);

        await _accountRepository.SaveChangesAsync();

        return account;
    }

    public async Task<BankAccount> WithdrawAsync(
        string accountNumber,
        decimal amount)
    {
        var account = await _accountRepository
            .GetByAccountNumberAsync(accountNumber);

        if (account == null)
            throw new InvalidOperationException("Account not found.");

        account.Withdraw(amount);

        var transaction = new Transaction(
            $"TXN-{Guid.NewGuid():N}",
            account.Id,
            amount,
            "Withdrawal");

        transaction.MarkCompleted();

        await _transactionRepository.AddAsync(transaction);

        await _accountRepository.SaveChangesAsync();

        return account;
    }

    public async Task<List<Transaction>> GetTransactionHistoryAsync(
        string accountNumber)
    {
        var account = await _accountRepository
            .GetByAccountNumberAsync(accountNumber);

        if (account == null)
            throw new InvalidOperationException("Account not found.");

        return await _transactionRepository
            .GetByAccountIdAsync(account.Id);
    }

    public async Task<AccountStatementResult> GetAccountStatementAsync(
    string accountNumber,
    DateTime startDate,
    DateTime endDate)
    {
        if (startDate.Date > endDate.Date)
            throw new ArgumentException("Start date cannot be after end date.");

        var account = await _accountRepository
            .GetByAccountNumberAsync(accountNumber);

        if (account == null)
            throw new InvalidOperationException("Account not found.");

        if (account.InitialBalance == null)
            throw new InvalidOperationException(
                "Historical statement is unavailable because the account's initial balance is unknown.");

        if (startDate.Date < account.CreatedAtUtc.Date)
            throw new ArgumentException(
                "Statement start date cannot be before account creation.");

        var periodStart = startDate.Date;
        var periodEnd = endDate.Date.AddDays(1).AddTicks(-1);

        decimal openingBalance = account.InitialBalance.Value;

        // Calculate all completed transactions before the statement period.
        if (periodStart > account.CreatedAtUtc.Date)
        {
            var previousTransactions =
                await _transactionRepository.GetByAccountIdAndDateRangeAsync(
                    account.Id,
                    account.CreatedAtUtc,
                    periodStart.AddTicks(-1));

            foreach (var transaction in previousTransactions)
            {
                if (transaction.Status != "Completed")
                    continue;

                if (transaction.ToAccountId == account.Id)
                    openingBalance += transaction.Amount;

                if (transaction.FromAccountId == account.Id)
                    openingBalance -= transaction.Amount;
            }
        }

        // Fetch transactions within the selected period.
        var transactions =
            await _transactionRepository.GetByAccountIdAndDateRangeAsync(
                account.Id,
                periodStart,
                periodEnd);

        transactions = transactions
            .Where(x => x.Status == "Completed")
            .OrderBy(x => x.CreatedAtUtc)
            .ToList();

        decimal totalDeposits = 0;
        decimal totalWithdrawals = 0;

        foreach (var transaction in transactions)
        {
            if (transaction.ToAccountId == account.Id)
                totalDeposits += transaction.Amount;

            if (transaction.FromAccountId == account.Id)
                totalWithdrawals += transaction.Amount;
        }

        decimal closingBalance =
            openingBalance + totalDeposits - totalWithdrawals;

        return new AccountStatementResult
        {
            AccountNumber = account.AccountNumber,
            StartDate = periodStart,
            EndDate = endDate.Date,
            OpeningBalance = openingBalance,
            TotalDeposits = totalDeposits,
            TotalWithdrawals = totalWithdrawals,
            ClosingBalance = closingBalance,
            AccountId = account.Id,
            Transactions = transactions
        };
    }

}
