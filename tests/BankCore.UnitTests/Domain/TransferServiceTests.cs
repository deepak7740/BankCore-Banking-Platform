
using BankCore.Application.Services;
using BankCore.Domain.Entities;
using Xunit;

namespace BankCore.UnitTests.Domain;

public class TransferServiceTests
{
    private (BankAccount sender, BankAccount receiver,
        TransferService service) CreateTransferService()
    {
        var sender = new BankAccount(
            "ACC1001", Guid.NewGuid(), "Savings", 10000);

        var receiver = new BankAccount(
            "ACC1002", Guid.NewGuid(), "Savings", 5000);

        var accounts = new List<BankAccount>
        {
            sender,
            receiver
        };

        var service = new TransferService(accounts);

        return (sender, receiver, service);
    }

    [Fact]
    public async Task TransferAsync_WhenValid_ShouldTransferMoney()
    {
        var (sender, receiver, service) = CreateTransferService();

        var transactionId = await service.TransferAsync(
            sender.Id, receiver.Id, 2000);

        Assert.NotEqual(Guid.Empty, transactionId);
        Assert.Equal(8000, sender.Balance);
        Assert.Equal(7000, receiver.Balance);
    }

    [Fact]
    public async Task TransferAsync_WhenInsufficientBalance_ShouldThrowException()
    {
        var (sender, receiver, service) = CreateTransferService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                sender.Id, receiver.Id, 20000));

        Assert.Equal(10000, sender.Balance);
        Assert.Equal(5000, receiver.Balance);
    }

    [Fact]
    public async Task TransferAsync_WhenSameAccount_ShouldThrowException()
    {
        var (sender, _, service) = CreateTransferService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                sender.Id, sender.Id, 1000));
    }

    [Fact]
    public async Task TransferAsync_WhenAmountIsInvalid_ShouldThrowException()
    {
        var (sender, receiver, service) = CreateTransferService();

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.TransferAsync(
                sender.Id, receiver.Id, -100));
    }

    [Fact]
    public async Task TransferAsync_WhenSourceAccountDoesNotExist_ShouldThrowException()
    {
        var (_, receiver, service) = CreateTransferService();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.TransferAsync(
                Guid.NewGuid(), receiver.Id, 1000));
    }
}
