
using BankCore.Domain.Entities;

namespace BankCore.Domain.Services;

public class LedgerValidator
{
    public void ValidateEntries(IEnumerable<LedgerEntry> entries)
    {
        if (entries == null)
            throw new ArgumentNullException(nameof(entries));

        var ledgerEntries = entries.ToList();

        if (ledgerEntries.Count < 2)
            throw new InvalidOperationException(
                "A transaction must contain at least two ledger entries.");

        var debitTotal = ledgerEntries
            .Where(x => x.EntryType == "Debit")
            .Sum(x => x.Amount);

        var creditTotal = ledgerEntries
            .Where(x => x.EntryType == "Credit")
            .Sum(x => x.Amount);

        if (debitTotal != creditTotal)
            throw new InvalidOperationException(
                "Total debit must equal total credit.");
    }
}
