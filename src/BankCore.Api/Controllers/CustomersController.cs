
using BankCore.Api.Contracts.Customers;
using BankCore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankCore.Api.Controllers;

[ApiController]
[Route("api/v1/customers")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _customerService;

    public CustomersController(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(
        [FromBody] CreateCustomerRequest request)
    {
        try
        {
            var customer = await _customerService.RegisterCustomerAsync(
                request.CustomerNumber,
                request.FirstName,
                request.LastName,
                request.Email);

            var response = new CustomerResponse
            {
                Id = customer.Id,
                CustomerNumber = customer.CustomerNumber,
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                FullName = customer.FullName,
                Email = customer.Email,
                CreatedAtUtc = customer.CreatedAtUtc
            };

            return CreatedAtAction(
                nameof(GetCustomerById),
                new { id = customer.Id },
                response);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCustomerById(Guid id)
    {
        var customer = await _customerService.GetCustomerByIdAsync(id);

        if (customer == null)
        {
            return NotFound(new { message = "Customer not found." });
        }

        var response = new CustomerResponse
        {
            Id = customer.Id,
            CustomerNumber = customer.CustomerNumber,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            FullName = customer.FullName,
            Email = customer.Email,
            CreatedAtUtc = customer.CreatedAtUtc
        };

        return Ok(response);
    }
}

