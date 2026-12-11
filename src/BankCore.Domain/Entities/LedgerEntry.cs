
namespace BankCore.Domain.Entities;

public class LedgerEntry
{
    public Guid Id { get; private set; }

    public Guid TransactionId { get; private set; }

    public Guid AccountId { get; private set; }

    public string EntryType { get; private set; }

    public decimal Amount { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private LedgerEntry()
    {
        EntryType = string.Empty;
    }

    public LedgerEntry(
        Guid transactionId,
        Guid accountId,
        string entryType,
        decimal amount)
    {
        if (transactionId == Guid.Empty)
            throw new ArgumentException("Transaction ID is required.");

        if (accountId == Guid.Empty)
            throw new ArgumentException("Account ID is required.");

        if (entryType != "Debit" && entryType != "Credit")
            throw new ArgumentException("Entry type must be Debit or Credit.");

        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        Id = Guid.NewGuid();
        TransactionId = transactionId;
        AccountId = accountId;
        EntryType = entryType;
        Amount = amount;
        CreatedAtUtc = DateTime.UtcNow;
    }
}
