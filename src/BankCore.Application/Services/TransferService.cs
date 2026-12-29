using BankCore.Application.Interfaces;
using BankCore.Application.Models;
using BankCore.Domain.Entities;
using BankCore.Domain.Services;

namespace BankCore.Application.Services;

public class TransferService : ITransferService
{
    private readonly IBankAccountRepository _accountRepository;
    private readonly ITransactionRepository _transactionRepository;
    private readonly ILedgerRepository _ledgerRepository;
    private readonly LedgerValidator _ledgerValidator;

    public TransferService(
        IBankAccountRepository accountRepository,
        ITransactionRepository transactionRepository,
        ILedgerRepository ledgerRepository)
    {
        _accountRepository = accountRepository;
        _transactionRepository = transactionRepository;
        _ledgerRepository = ledgerRepository;
        _ledgerValidator = new LedgerValidator();
    }

    public async Task<TransferResult> TransferAsync(
        string fromAccountNumber,
        string toAccountNumber,
        decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException(
                "Transfer amount must be greater than zero.");

        if (fromAccountNumber == toAccountNumber)
            throw new InvalidOperationException(
                "Cannot transfer to the same account.");

        var fromAccount =
            await _accountRepository.GetByAccountNumberAsync(
                fromAccountNumber);

        var toAccount =
            await _accountRepository.GetByAccountNumberAsync(
                toAccountNumber);

        if (fromAccount == null)
            throw new InvalidOperationException(
                "Source account not found.");

        if (toAccount == null)
            throw new InvalidOperationException(
                "Destination account not found.");

        if (fromAccount.Id == toAccount.Id)
            throw new InvalidOperationException(
                "Cannot transfer to the same account.");

        var transaction = new Transaction(
            $"TXN-{Guid.NewGuid():N}",
            fromAccount.Id,
            toAccount.Id,
            amount);

        // Debit source account
        fromAccount.Withdraw(amount);

        // Credit destination account
        toAccount.Deposit(amount);

        var entries = new List<LedgerEntry>
        {
            new LedgerEntry(
                transaction.Id,
                fromAccount.Id,
                "Debit",
                amount),

            new LedgerEntry(
                transaction.Id,
                toAccount.Id,
                "Credit",
                amount)
        };

        _ledgerValidator.ValidateEntries(entries);

        transaction.MarkCompleted();

        await _transactionRepository.AddAsync(transaction);

        foreach (var entry in entries)
        {
            await _ledgerRepository.AddAsync(entry);
        }

        // Persist all changes together
        await _accountRepository.SaveChangesAsync();

        return new TransferResult
        {
            TransactionId = transaction.Id,
            TransactionReference = transaction.TransactionReference,
            FromAccountNumber = fromAccount.AccountNumber,
            ToAccountNumber = toAccount.AccountNumber,
            Amount = amount,
            FromAccountBalance = fromAccount.Balance,
            ToAccountBalance = toAccount.Balance,
            Status = transaction.Status,
            CreatedAtUtc = transaction.CreatedAtUtc
        };
    }
}