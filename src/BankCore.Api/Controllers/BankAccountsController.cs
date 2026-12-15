
using BankCore.Api.Contracts.Accounts;
using BankCore.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BankCore.Api.Controllers;

[ApiController]
[Route("api/v1/accounts")]
public class BankAccountsController : ControllerBase
{
    private readonly IBankAccountService _accountService;

    public BankAccountsController(IBankAccountService accountService)
    {
        _accountService = accountService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount(
        [FromBody] CreateBankAccountRequest request)
    {
        try
        {
            var account = await _accountService.CreateAccountAsync(
                request.CustomerNumber,
                request.AccountType,
                request.OpeningBalance);

            var response = new BankAccountResponse
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                CustomerNumber = request.CustomerNumber,
                AccountType = account.AccountType,
                Balance = account.Balance,
                Status = account.Status,
                CreatedAtUtc = account.CreatedAtUtc
            };

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("customer/{customerNumber}")]
    public async Task<IActionResult> GetAccountsByCustomer(
        string customerNumber)
    {
        try
        {
            var accounts = await _accountService
                .GetAccountsByCustomerNumberAsync(customerNumber);

            var response = accounts.Select(account =>
                new BankAccountResponse
                {
                    Id = account.Id,
                    AccountNumber = account.AccountNumber,
                    CustomerNumber = customerNumber,
                    AccountType = account.AccountType,
                    Balance = account.Balance,
                    Status = account.Status,
                    CreatedAtUtc = account.CreatedAtUtc
                });

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}
