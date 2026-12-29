using BankCore.Api.Contracts.Accounts;
using FluentValidation;

namespace BankCore.Api.Validators;

public class WithdrawalRequestValidator
    : AbstractValidator<WithdrawalRequest>
{
    public WithdrawalRequestValidator()
    {
        RuleFor(x => x.AccountNumber).NotEmpty();
        RuleFor(x => x.Amount).GreaterThan(0);
    }
}