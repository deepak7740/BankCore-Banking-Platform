using BankCore.Application.Models;

namespace BankCore.Application.Interfaces;

public interface ITransferService
{
    Task<TransferResult> TransferAsync(
        string fromAccountNumber,
        string toAccountNumber,
        decimal amount);
}