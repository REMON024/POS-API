using FluentValidation;

namespace POS.Application.Features.Accounting.Commands.CreateFiscalPeriod;

public sealed class CreateFiscalPeriodValidator : AbstractValidator<CreateFiscalPeriodCommand>
{
    public CreateFiscalPeriodValidator()
    {
        RuleFor(x => x.Year).InclusiveBetween(2000, 2100);
        RuleFor(x => x.Month).InclusiveBetween(1, 12);
    }
}
