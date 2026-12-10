
using BankCore.Domain.Entities;

namespace BankCore.UnitTests.Domain;

public class BankAccountTests
{
    private BankAccount CreateAccount(decimal openingBalance = 10000)
    {
        return new BankAccount(
            "ACC1001",
            Guid.NewGuid(),
            "Savings",
            openingBalance);
    }

    [Fact]
    public void Deposit_ShouldIncreaseBalance()
    {
        var account = CreateAccount();

        account.Deposit(5000);

        Assert.Equal(15000, account.Balance);
    }

    [Fact]
    public void Withdraw_ShouldDecreaseBalance()
    {
        var account = CreateAccount();

        account.Withdraw(2000);

        Assert.Equal(8000, account.Balance);
    }

    [Fact]
    public void Withdraw_WhenInsufficientBalance_ShouldThrowException()
    {
        var account = CreateAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.Withdraw(20000));
    }

    [Fact]
    public void Deposit_WhenAmountIsNegative_ShouldThrowException()
    {
        var account = CreateAccount();

        Assert.Throws<ArgumentException>(
            () => account.Deposit(-500));
    }

    [Fact]
    public void CloseAccount_WhenBalanceIsZero_ShouldCloseAccount()
    {
        var account = CreateAccount(0);

        account.CloseAccount();

        Assert.Equal("Closed", account.Status);
    }

    [Fact]
    public void CloseAccount_WhenBalanceIsNotZero_ShouldThrowException()
    {
        var account = CreateAccount();

        Assert.Throws<InvalidOperationException>(
            () => account.CloseAccount());
    }
}
