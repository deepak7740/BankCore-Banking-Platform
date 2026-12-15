namespace BankCore.Api.Contracts.Customers;

public class CustomerResponse
{
    public Guid Id { get; set; }

    public string CustomerNumber { get; set; } = string.Empty;

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public DateTime CreatedAtUtc { get; set; }
}