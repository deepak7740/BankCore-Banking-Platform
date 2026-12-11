
using BankCore.Domain.Entities;
using BankCore.Domain.Services;
using Xunit;

namespace BankCore.UnitTests.Domain;

public class LedgerValidatorTests
{
    private readonly LedgerValidator _validator = new();

    [Fact]
    public void ValidateEntries_WhenDebitEqualsCredit_ShouldPass()
    {
        var transactionId = Guid.NewGuid();

        var entries = new List<LedgerEntry>
        {
            new LedgerEntry(
                transactionId, Guid.NewGuid(), "Debit", 5000),

            new LedgerEntry(
                transactionId, Guid.NewGuid(), "Credit", 5000)
        };

        _validator.ValidateEntries(entries);
    }

    [Fact]
    public void ValidateEntries_WhenDebitDoesNotEqualCredit_ShouldThrowException()
    {
        var transactionId = Guid.NewGuid();

        var entries = new List<LedgerEntry>
        {
            new LedgerEntry(
                transactionId, Guid.NewGuid(), "Debit", 5000),

            new LedgerEntry(
                transactionId, Guid.NewGuid(), "Credit", 4000)
        };

        Assert.Throws<InvalidOperationException>(
            () => _validator.ValidateEntries(entries));
    }

    [Fact]
    public void ValidateEntries_WhenOnlyOneEntry_ShouldThrowException()
    {
        var entries = new List<LedgerEntry>
        {
            new LedgerEntry(
                Guid.NewGuid(), Guid.NewGuid(), "Debit", 5000)
        };

        Assert.Throws<InvalidOperationException>(
            () => _validator.ValidateEntries(entries));
    }
}
