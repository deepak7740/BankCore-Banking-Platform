using BankCore.Domain.Entities;

namespace BankCore.Application.Interfaces;

public interface ILedgerRepository
{
    Task AddAsync(LedgerEntry entry);
}