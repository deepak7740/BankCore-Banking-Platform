
using System.ComponentModel.DataAnnotations;

namespace BankCore.Api.Contracts.Accounts;

public class TransferRequest
{
    [Required]
    [StringLength(20)]
    public string FromAccountNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string ToAccountNumber { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999999")]
    public decimal Amount { get; set; }
}
