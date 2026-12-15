
using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(Guid id);

    Task<Customer?> GetByCustomerNumberAsync(string customerNumber);

    Task AddAsync(Customer customer);
}
