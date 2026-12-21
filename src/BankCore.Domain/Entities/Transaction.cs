
namespace BankCore.Domain.Entities;

public class Transaction
{
    public Guid Id { get; private set; }

    public string TransactionReference { get; private set; }

    public Guid? FromAccountId { get; private set; }

    public Guid? ToAccountId { get; private set; }

    public decimal Amount { get; private set; }

    public string TransactionType { get; private set; }

    public string Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Transaction()
    {
        TransactionReference = string.Empty;
        TransactionType = string.Empty;
        Status = string.Empty;
    }

    // Existing transfer constructor
    public Transaction(
        string transactionReference,
        Guid fromAccountId,
        Guid toAccountId,
        decimal amount)
    {
        if (string.IsNullOrWhiteSpace(transactionReference))
            throw new ArgumentException("Transaction reference is required.");

        if (fromAccountId == Guid.Empty || toAccountId == Guid.Empty)
            throw new ArgumentException("Valid account IDs are required.");

        if (fromAccountId == toAccountId)
            throw new ArgumentException("Source and destination accounts must differ.");

        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        Id = Guid.NewGuid();
        TransactionReference = transactionReference.Trim();
        FromAccountId = fromAccountId;
        ToAccountId = toAccountId;
        Amount = amount;
        TransactionType = "Transfer";
        Status = "Pending";
        CreatedAtUtc = DateTime.UtcNow;
    }

    // Deposit and withdrawal constructor
    public Transaction(
        string transactionReference,
        Guid accountId,
        decimal amount,
        string transactionType)
    {
        if (string.IsNullOrWhiteSpace(transactionReference))
            throw new ArgumentException("Transaction reference is required.");

        if (accountId == Guid.Empty)
            throw new ArgumentException("Valid account ID is required.");

        if (amount <= 0)
            throw new ArgumentException("Amount must be greater than zero.");

        if (transactionType != "Deposit" && transactionType != "Withdrawal")
            throw new ArgumentException("Invalid transaction type.");

        Id = Guid.NewGuid();
        TransactionReference = transactionReference.Trim();
        Amount = amount;
        TransactionType = transactionType;

        if (transactionType == "Deposit")
            ToAccountId = accountId;
        else
            FromAccountId = accountId;

        Status = "Pending";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void MarkCompleted()
    {
        if (Status != "Pending")
            throw new InvalidOperationException(
                "Only pending transactions can be completed.");

        Status = "Completed";
    }

    public void MarkFailed()
    {
        if (Status != "Pending")
            throw new InvalidOperationException(
                "Only pending transactions can be failed.");

        Status = "Failed";
    }
}
