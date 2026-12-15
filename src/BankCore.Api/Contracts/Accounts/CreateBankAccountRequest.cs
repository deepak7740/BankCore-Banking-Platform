
using System.ComponentModel.DataAnnotations;

namespace BankCore.Api.Contracts.Accounts;

public class CreateBankAccountRequest
{
    [Required]
    [StringLength(20)]
    public string CustomerNumber { get; set; } = string.Empty;

    [Required]
    [RegularExpression("^(Savings|Current)$",
        ErrorMessage = "Account type must be Savings or Current.")]
    public string AccountType { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "999999999999999")]
    public decimal OpeningBalance { get; set; }
}
