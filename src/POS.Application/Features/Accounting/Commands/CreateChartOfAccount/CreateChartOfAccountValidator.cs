using FluentValidation;

namespace POS.Application.Features.Accounting.Commands.CreateChartOfAccount;

public sealed class CreateChartOfAccountValidator : AbstractValidator<CreateChartOfAccountCommand>
{
    public CreateChartOfAccountValidator()
    {
        RuleFor(x => x.AccountCode)
            .NotEmpty()
            .MaximumLength(10)
            .Matches(@"^\d{4,10}$").WithMessage("Account code must be 4-10 digits.");

        RuleFor(x => x.AccountName)
            .NotEmpty()
            .MaximumLength(100);
    }
}
