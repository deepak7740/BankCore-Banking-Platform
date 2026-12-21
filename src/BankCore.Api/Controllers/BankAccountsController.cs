
using BankCore.Api.Contracts.Accounts;
using BankCore.Application.Interfaces;
using BankCore.Application.Services;
using Microsoft.AspNetCore.Mvc;
using BankCore.Api.Contracts.Transactions;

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

    [HttpPost("deposit")]
    public async Task<IActionResult> Deposit(DepositRequest request)
    {
        try
        {
            var account = await _accountService.DepositAsync(
                request.AccountNumber,
                request.Amount);

            return Ok(new BankAccountResponse
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                Balance = account.Balance,
                Status = account.Status,
                CreatedAtUtc = account.CreatedAtUtc
            });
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

    [HttpPost("withdraw")]
    public async Task<IActionResult> Withdraw(WithdrawalRequest request)
    {
        try
        {
            var account = await _accountService.WithdrawAsync(
            request.AccountNumber,
            request.Amount);

            return Ok(new BankAccountResponse
            {
                Id = account.Id,
                AccountNumber = account.AccountNumber,
                AccountType = account.AccountType,
                Balance = account.Balance,
                Status = account.Status,
                CreatedAtUtc = account.CreatedAtUtc
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("{accountNumber}/transactions")]
    public async Task<IActionResult> GetTransactionHistory(
        string accountNumber)
    {
        try
        {
            var transactions = await _accountService
                .GetTransactionHistoryAsync(accountNumber);

            var response = transactions.Select(transaction =>
                new TransactionResponse
                {
                    Id = transaction.Id,
                    TransactionReference = transaction.TransactionReference,
                    TransactionType = transaction.TransactionType,
                    Amount = transaction.Amount,
                    Status = transaction.Status,
                    CreatedAtUtc = transaction.CreatedAtUtc
                });

            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }


}
