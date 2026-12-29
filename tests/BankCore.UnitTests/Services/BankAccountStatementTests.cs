using BankCore.Application.Interfaces;
using BankCore.Application.Services;
using BankCore.Domain.Entities;
using Moq;
using Xunit;

namespace BankCore.UnitTests.Services;

public class BankAccountStatementTests
{
    [Fact]
    public async Task GetAccountStatementAsync_ShouldIgnoreFailedTransactions()
    {
        // Arrange
        var account = new BankAccount(
            "ACC1002",
            Guid.NewGuid(),
            "Savings",
            1000);

        var completedDeposit = new Transaction(
            "TXN-001",
            account.Id,
            200,
            "Deposit");

        completedDeposit.MarkCompleted();

        var failedDeposit = new Transaction(
            "TXN-002",
            account.Id,
            500,
            "Deposit");

        failedDeposit.MarkFailed();

        var transactions = new List<Transaction>
    {
        completedDeposit,
        failedDeposit
    };

        var customerRepository =
            new Mock<ICustomerRepository>();

        var accountRepository =
            new Mock<IBankAccountRepository>();

        var transactionRepository =
            new Mock<ITransactionRepository>();

        accountRepository
            .Setup(x => x.GetByAccountNumberAsync("ACC1002"))
            .ReturnsAsync(account);

        transactionRepository
            .Setup(x => x.GetByAccountIdAndDateRangeAsync(
                account.Id,
                It.IsAny<DateTime>(),
                It.IsAny<DateTime>()))
            .ReturnsAsync(transactions);

        var service = new BankAccountService(
            customerRepository.Object,
            accountRepository.Object,
            transactionRepository.Object);

        var today = DateTime.UtcNow.Date;

        // Act
        var result = await service.GetAccountStatementAsync(
            "ACC1002",
            today,
            today);

        // Assert
        Assert.Equal(1000, result.OpeningBalance);
        Assert.Equal(200, result.TotalDeposits);
        Assert.Equal(1200, result.ClosingBalance);
        Assert.Single(result.Transactions);
    }
}