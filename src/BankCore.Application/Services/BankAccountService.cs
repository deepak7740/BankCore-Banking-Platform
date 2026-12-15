
using System.Security.Cryptography;
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;

namespace BankCore.Application.Services;

public class BankAccountService : IBankAccountService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IBankAccountRepository _accountRepository;

    public BankAccountService(
        ICustomerRepository customerRepository,
        IBankAccountRepository accountRepository)
    {
        _customerRepository = customerRepository;
        _accountRepository = accountRepository;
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
}
