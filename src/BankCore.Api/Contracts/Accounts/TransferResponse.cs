
namespace BankCore.Api.Contracts.Accounts;

public class TransferResponse
{
    public Guid TransactionId { get; set; }

    public string TransactionReference { get; set; } = string.Empty;

    public string FromAccountNumber { get; set; } = string.Empty;

    public string ToAccountNumber { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public decimal FromAccountBalance { get; set; }

    public decimal ToAccountBalance { get; set; }

    public string Status { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}
