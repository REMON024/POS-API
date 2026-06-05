using FluentValidation;

namespace POS.Application.Features.Accounting.Commands.CreateJournalEntry;

public sealed class CreateJournalEntryValidator : AbstractValidator<CreateJournalEntryCommand>
{
    public CreateJournalEntryValidator()
    {
        RuleFor(x => x.FiscalPeriodId).NotEmpty();
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        RuleFor(x => x.CreatedBy).NotEmpty();
        RuleFor(x => x.Lines)
            .NotEmpty().WithMessage("Journal entry must have at least one line.")
            .Must(lines => lines.Count >= 2).WithMessage("Journal entry must have at least two lines.");

        RuleForEach(x => x.Lines).ChildRules(line =>
        {
            line.RuleFor(l => l.AccountId).NotEmpty();
            line.RuleFor(l => l.Debit).GreaterThanOrEqualTo(0);
            line.RuleFor(l => l.Credit).GreaterThanOrEqualTo(0);
            line.RuleFor(l => l).Must(l => l.Debit > 0 || l.Credit > 0)
                .WithMessage("Each line must have either a debit or credit amount.");
            line.RuleFor(l => l).Must(l => !(l.Debit > 0 && l.Credit > 0))
                .WithMessage("A line cannot have both debit and credit.");
        });
    }
}
