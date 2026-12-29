using BankCore.Domain.Entities;

namespace BankCore.Application.Models;

public class AccountStatementResult
{
    public string AccountNumber { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public decimal OpeningBalance { get; set; }

    public decimal TotalDeposits { get; set; }

    public decimal TotalWithdrawals { get; set; }

    public decimal ClosingBalance { get; set; }

    public List<Transaction> Transactions { get; set; } = new();
    public Guid AccountId { get; set; }
}