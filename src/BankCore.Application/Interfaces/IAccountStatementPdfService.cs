using BankCore.Application.Models;

namespace BankCore.Application.Interfaces;

public interface IAccountStatementPdfService
{
    Task<byte[]> GenerateStatementPdfAsync(
        AccountStatementResult statement);
}