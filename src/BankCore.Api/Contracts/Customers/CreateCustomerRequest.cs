using System.ComponentModel.DataAnnotations;

namespace BankCore.Api.Contracts.Customers;

public class CreateCustomerRequest
{
    [Required]
    [StringLength(20)]
    public string CustomerNumber { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
}