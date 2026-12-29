
using BankCore.Api.Contracts.Accounts;
using BankCore.Application.Interfaces;
using BankCore.Application.Services;
using Microsoft.AspNetCore.Mvc;
using BankCore.Api.Contracts.Transactions;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace BankCore.Api.Controllers;

[ApiController]
[Route("api/v1/accounts")]
[Authorize]
public class BankAccountsController : ControllerBase
{
    private readonly IBankAccountService _accountService;
    private readonly ITransferService _transferService;
    private readonly IAccountStatementPdfService _statementPdfService;
    private readonly IBankAccountRepository _accountRepository;
    private readonly ICustomerRepository _customerRepository;
    
    public BankAccountsController(
    IBankAccountService accountService,
    ITransferService transferService,
    IAccountStatementPdfService statementPdfService,
    IBankAccountRepository accountRepository,
    ICustomerRepository customerRepository)
    {
        _accountService = accountService;
        _transferService = transferService;
        _statementPdfService = statementPdfService;
        _accountRepository = accountRepository;
        _customerRepository = customerRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateAccount([FromBody] CreateBankAccountRequest request)
    {
        if (!await OwnsCustomerAsync(request.CustomerNumber))
            return Forbid();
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
        if (!await OwnsCustomerAsync(customerNumber))
            return Forbid();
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
        if (!await OwnsAccountAsync(request.AccountNumber))
            return Forbid();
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
        if (!await OwnsAccountAsync(request.AccountNumber))
            return Forbid();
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
        if (!await OwnsAccountAsync(accountNumber))
            return Forbid();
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

    [HttpPost("transfer")]
    public async Task<IActionResult> Transfer(
    [FromBody] TransferRequest request)
    {
        try
        {
            var result = await _transferService.TransferAsync(
                request.FromAccountNumber,
                request.ToAccountNumber,
                request.Amount);

            var response = new TransferResponse
            {
                TransactionId = result.TransactionId,
                TransactionReference = result.TransactionReference,
                FromAccountNumber = result.FromAccountNumber,
                ToAccountNumber = result.ToAccountNumber,
                Amount = result.Amount,
                FromAccountBalance = result.FromAccountBalance,
                ToAccountBalance = result.ToAccountBalance,
                Status = result.Status,
                CreatedAtUtc = result.CreatedAtUtc
            };

            return Ok(response);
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

    [HttpGet("{accountNumber}/statement")]
    public async Task<IActionResult> GetAccountStatement(
    string accountNumber,
    [FromQuery] DateTime startDate,
    [FromQuery] DateTime endDate)
    {
        if (!await OwnsAccountAsync(accountNumber))
            return Forbid();
        try
        {
            var result = await _accountService.GetAccountStatementAsync(
                accountNumber,
                startDate,
                endDate);

            var response = new
            {
                result.AccountNumber,
                result.StartDate,
                result.EndDate,
                result.OpeningBalance,
                result.TotalDeposits,
                result.TotalWithdrawals,
                result.ClosingBalance,

                Transactions = result.Transactions.Select(transaction =>
                    new TransactionResponse
                    {
                        Id = transaction.Id,
                        TransactionReference = transaction.TransactionReference,
                        TransactionType = transaction.TransactionType,
                        Amount = transaction.Amount,
                        Status = transaction.Status,
                        CreatedAtUtc = transaction.CreatedAtUtc
                    })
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


    [HttpGet("{accountNumber}/statement/pdf")]
    public async Task<IActionResult> DownloadAccountStatementPdf(
    string accountNumber,
    [FromQuery] DateTime startDate,
    [FromQuery] DateTime endDate)
    {
        if (!await OwnsAccountAsync(accountNumber))
            return Forbid();
        try
        {
            var statement = await _accountService.GetAccountStatementAsync(
                accountNumber,
                startDate,
                endDate);

            var pdfBytes = await _statementPdfService.GenerateStatementPdfAsync(
                statement);

            var fileName =
                $"BankCore-Statement-{accountNumber}-{startDate:yyyyMMdd}-{endDate:yyyyMMdd}.pdf";

            return File(pdfBytes, "application/pdf", fileName);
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
    private bool IsAdmin()
    {
        return User.IsInRole("Admin");
    }

    private async Task<bool> OwnsAccountAsync(string accountNumber)
    {
        if (IsAdmin())
            return true;

        var customerIdClaim = User.FindFirst("CustomerId")?.Value;

        if (!Guid.TryParse(customerIdClaim, out var customerId))
            return false;

        var account = await _accountRepository
            .GetByAccountNumberAsync(accountNumber);

        return account != null && account.CustomerId == customerId;
    }

    private async Task<bool> OwnsCustomerAsync(string customerNumber)
    {
        if (IsAdmin())
            return true;

        var customerIdClaim = User.FindFirst("CustomerId")?.Value;

        if (!Guid.TryParse(customerIdClaim, out var customerId))
            return false;

        var customer = await _customerRepository
            .GetByCustomerNumberAsync(customerNumber);

        return customer != null && customer.Id == customerId;
    }
}
