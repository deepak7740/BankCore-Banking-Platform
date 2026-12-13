
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;
using BankCore.Domain.Services;

namespace BankCore.Application.Services;

public class TransferService : ITransferService
{
    private readonly List<BankAccount> _accounts;

    private readonly List<Transaction> _transactions = new();

    private readonly List<LedgerEntry> _ledgerEntries = new();

    private readonly LedgerValidator _ledgerValidator;

    public TransferService(List<BankAccount> accounts)
    {
        _accounts = accounts;
        _ledgerValidator = new LedgerValidator();
    }

    public Task<Guid> TransferAsync(
        Guid fromAccountId,
        Guid toAccountId,
        decimal amount)
    {
        if (fromAccountId == toAccountId)
            throw new InvalidOperationException(
                "Cannot transfer to the same account.");

        if (amount <= 0)
            throw new ArgumentException(
                "Transfer amount must be greater than zero.");

        var fromAccount = _accounts
            .FirstOrDefault(x => x.Id == fromAccountId);

        var toAccount = _accounts
            .FirstOrDefault(x => x.Id == toAccountId);

        if (fromAccount == null)
            throw new InvalidOperationException(
                "Source account not found.");

        if (toAccount == null)
            throw new InvalidOperationException(
                "Destination account not found.");

        var transaction = new Transaction(
            $"TXN-{Guid.NewGuid():N}",
            fromAccountId,
            toAccountId,
            amount);

        // Debit sender
        fromAccount.Withdraw(amount);

        // Credit receiver
        toAccount.Deposit(amount);

        var entries = new List<LedgerEntry>
        {
            new LedgerEntry(
                transaction.Id,
                fromAccountId,
                "Debit",
                amount),

            new LedgerEntry(
                transaction.Id,
                toAccountId,
                "Credit",
                amount)
        };

        _ledgerValidator.ValidateEntries(entries);

        transaction.MarkCompleted();

        _transactions.Add(transaction);
        _ledgerEntries.AddRange(entries);

        return Task.FromResult(transaction.Id);
    }
}
