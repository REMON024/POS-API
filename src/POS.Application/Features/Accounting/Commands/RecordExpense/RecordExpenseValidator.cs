using FluentValidation;

namespace POS.Application.Features.Accounting.Commands.RecordExpense;

public sealed class RecordExpenseValidator : AbstractValidator<RecordExpenseCommand>
{
    public RecordExpenseValidator()
    {
        RuleFor(x => x.FiscalPeriodId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.Amount).GreaterThan(0);
        RuleFor(x => x.CreatedBy).NotEmpty();
        RuleFor(x => x.PaidAt).LessThanOrEqualTo(DateTime.UtcNow.AddDays(1));
    }
}
