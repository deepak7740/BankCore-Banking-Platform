
namespace BankCore.Application.Interfaces;

public interface ITransferService
{
    Task<Guid> TransferAsync(
        Guid fromAccountId,
        Guid toAccountId,
        decimal amount);
}
