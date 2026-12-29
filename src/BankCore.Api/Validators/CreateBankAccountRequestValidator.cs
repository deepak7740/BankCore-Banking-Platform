using BankCore.Api.Contracts.Accounts;
using FluentValidation;

namespace BankCore.Api.Validators;

public class CreateBankAccountRequestValidator
    : AbstractValidator<CreateBankAccountRequest>
{
    public CreateBankAccountRequestValidator()
    {
        RuleFor(x => x.CustomerNumber).NotEmpty();

        RuleFor(x => x.AccountType)
            .Must(x => x == "Savings" || x == "Current")
            .WithMessage("Account type must be Savings or Current.");

        RuleFor(x => x.OpeningBalance).GreaterThanOrEqualTo(0);
    }
}