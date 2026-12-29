using BankCore.Application.Interfaces;
using BankCore.Application.Services;
using BankCore.Domain.Entities;
using Moq;
using System.Timers;
using Xunit;

namespace BankCore.UnitTests.Domain;

public class TransferServiceTests
{
    private (
        BankAccount sender,
        BankAccount receiver,
        TransferService service,
        Mock<IBankAccountRepository> accountRepository,
        Mock<ITransactionRepository> transactionRepository,
        Mock<ILedgerRepository> ledgerRepository
    ) CreateTransferService()
    {
        var sender = new BankAccount(
            "ACC1001", Guid.NewGuid(), "Savings", 10000);

        var receiver = new BankAccount(
            "ACC1002", Guid.NewGuid(), "Savings", 5000);

        var accountRepository =
            new Mock<IBankAccountRepository>();

        var transactionRepository =
            new Mock<ITransactionRepository>();

        var ledgerRepository =
            new Mock<ILedgerRepository>();

        accountRepository
            .Setup(x => x.GetByAccountNumberAsync("ACC1001"))
            .ReturnsAsync(sender);

        accountRepository
            .Setup(x => x.GetByAccountNumberAsync("ACC1002"))
            .ReturnsAsync(receiver);

        accountRepository
            .Setup(x => x.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        transactionRepository
            .Setup(x => x.AddAsync(It.IsAny<Transaction>()))
            .Returns(Task.CompletedTask);

        ledgerRepository
            .Setup(x => x.AddAsync(It.IsAny<LedgerEntry>()))
            .Returns(Task.CompletedTask);

        var service = new TransferService(
            accountRepository.Object,
            transactionRepository.Object,
            ledgerRepository.Object);

        return (
            sender,
            receiver,
            service,
            accountRepository,
            transactionRepository,
            ledgerRepository
        );
    }

    [Fact]
    public async Task TransferAsync_WhenValid_ShouldTransferMoney()
    {
        var (sender, receiver, service,
            _, transactionRepository, ledgerRepository)
            = CreateTransferService();

        var result = await service.TransferAsync(
            "ACC1001", "ACC1002", 2000);

        Assert.NotEqual(Guid.Empty, result.TransactionId);
        Assert.Equal(8000, sender.Balance);
        Assert.Equal(7000, receiver.Balance);
        Assert.Equal("Completed", result.Status);

        transactionRepository.Verify(
            x => x.AddAsync(It.IsAny<Transaction>()),
            Times.Once);

        ledgerRepository.Verify(
            x => x.AddAsync(It.IsAny<LedgerEntry>()),
            Times.Exactly(2));
    }

    [Fact]
    public async Task TransferAsync_WhenInsufficientBalance_ShouldThrowException()
    {
        var (sender, receiver, service, _, _, _) =
            CreateTransferService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                "ACC1001", "ACC1002", 20000));

        Assert.Equal(10000, sender.Balance);
        Assert.Equal(5000, receiver.Balance);
    }

    [Fact]
    public async Task TransferAsync_WhenSameAccount_ShouldThrowException()
    {
        var (_, _, service, _, _, _) =
            CreateTransferService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                "ACC1001", "ACC1001", 1000));
    }

    [Fact]
    public async Task TransferAsync_WhenAmountIsInvalid_ShouldThrowException()
    {
        var (_, _, service, _, _, _) =
            CreateTransferService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.TransferAsync(
                "ACC1001", "ACC1002", -100));
    }

    [Fact]
    public async Task TransferAsync_WhenSourceAccountDoesNotExist_ShouldThrowException()
    {
        var (_, _, service, accountRepository, _, _) =
            CreateTransferService();

        accountRepository
            .Setup(x => x.GetByAccountNumberAsync("ACC9999"))
            .ReturnsAsync((BankAccount?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                "ACC9999", "ACC1002", 1000));
    }
}