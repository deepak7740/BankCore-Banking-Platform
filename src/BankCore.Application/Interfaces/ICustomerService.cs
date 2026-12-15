
using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface ICustomerService
{
    Task<Customer> RegisterCustomerAsync(
        string customerNumber,
        string firstName,
        string lastName,
        string email);

    Task<Customer?> GetCustomerByIdAsync(Guid id);
}
    