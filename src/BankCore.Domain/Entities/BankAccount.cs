
namespace BankCore.Domain.Entities;

public class BankAccount
{
    public Guid Id { get; private set; }

    public string AccountNumber { get; private set; }

    public Guid CustomerId { get; private set; }

    public string AccountType { get; private set; }

    public decimal Balance { get; private set; }

    public string Status { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }
    public decimal? InitialBalance { get; private set; }

    private BankAccount()
    {
        AccountNumber = string.Empty;
        AccountType = string.Empty;
        Status = string.Empty;
    }

    public BankAccount(
        string accountNumber,
        Guid customerId,
        string accountType,
        decimal openingBalance)
    {
        if (string.IsNullOrWhiteSpace(accountNumber))
            throw new ArgumentException("Account number is required.");

        if (customerId == Guid.Empty)
            throw new ArgumentException("Valid customer ID is required.");

        if (accountType != "Savings" && accountType != "Current")
            throw new ArgumentException("Invalid account type.");

        if (openingBalance < 0)
            throw new ArgumentException("Opening balance cannot be negative.");

        Id = Guid.NewGuid();
        AccountNumber = accountNumber.Trim();
        CustomerId = customerId;
        AccountType = accountType;
        InitialBalance = openingBalance;
        Balance = openingBalance;
        Status = "Active";
        CreatedAtUtc = DateTime.UtcNow;
    }

    public void Deposit(decimal amount)
    {
        EnsureActive();

        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be greater than zero.");

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        EnsureActive();

        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be greater than zero.");

        if (amount > Balance)
            throw new InvalidOperationException("Insufficient balance.");

        Balance -= amount;
    }

    public void CloseAccount()
    {
        EnsureActive();

        if (Balance != 0)
            throw new InvalidOperationException(
                "Account balance must be zero before closing.");

        Status = "Closed";
    }

    private void EnsureActive()
    {
        if (Status != "Active")
            throw new InvalidOperationException("Account is not active.");
    }
}

