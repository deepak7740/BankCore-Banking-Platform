using BankCore.Api.Contracts.Accounts;
using FluentValidation;

namespace BankCore.Api.Validators;

public class DepositRequestValidator : AbstractValidator<DepositRequest>
{
    public DepositRequestValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}