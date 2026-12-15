
using BankCore.Application.Interfaces;
using BankCore.Domain.Entities;

namespace BankCore.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Customer> RegisterCustomerAsync(
        string customerNumber,
        string firstName,
        string lastName,
        string email)
    {
        var existingCustomer =
            await _customerRepository.GetByCustomerNumberAsync(customerNumber);

        if (existingCustomer != null)
        {
            throw new InvalidOperationException(
                "Customer number already exists.");
        }

        var customer = new Customer(
            customerNumber,
            firstName,
            lastName,
            email);

        await _customerRepository.AddAsync(customer);

        return customer;
    }

    public async Task<Customer?> GetCustomerByIdAsync(Guid id)
    {
        return await _customerRepository.GetByIdAsync(id);
    }
}
