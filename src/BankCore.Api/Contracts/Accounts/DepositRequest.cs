
using System.ComponentModel.DataAnnotations;

namespace BankCore.Api.Contracts.Accounts;

public class DepositRequest
{
    [Required]
    [StringLength(20)]
    public string AccountNumber { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "999999999999999")]
    public decimal Amount { get; set; }
}
