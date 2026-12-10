
namespace BankCore.Domain.Entities;

public class Customer
{
    public Guid Id { get; private set; }

    public string CustomerNumber { get; private set; }

    public string FirstName { get; private set; }

    public string LastName { get; private set; }

    public string Email { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    private Customer()
    {
        CustomerNumber = string.Empty;
        FirstName = string.Empty;
        LastName = string.Empty;
        Email = string.Empty;
    }

    public Customer(
        string customerNumber,
        string firstName,
        string lastName,
        string email)
    {
        if (string.IsNullOrWhiteSpace(customerNumber))
            throw new ArgumentException("Customer number is required.");

        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.");

        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email is required.");

        Id = Guid.NewGuid();
        CustomerNumber = customerNumber.Trim();
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        Email = email.Trim();
        CreatedAtUtc = DateTime.UtcNow;
    }

    public string FullName => $"{FirstName} {LastName}";
}
