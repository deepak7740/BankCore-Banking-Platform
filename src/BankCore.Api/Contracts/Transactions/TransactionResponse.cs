
namespace BankCore.Api.Contracts.Transactions;

public class TransactionResponse
{
    public Guid Id { get; set; }

    public string TransactionReference { get; set; } = string.Empty;

    public string TransactionType { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}
