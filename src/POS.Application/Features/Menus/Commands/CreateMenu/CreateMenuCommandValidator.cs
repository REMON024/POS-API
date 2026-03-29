using FluentValidation;

namespace POS.Application.Features.Menus.Commands.CreateMenu;

public sealed class CreateMenuCommandValidator : AbstractValidator<CreateMenuCommand>
{
    public CreateMenuCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Menu name is required.")
            .MaximumLength(80);

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Menu code is required.")
            .MaximumLength(50)
            .Matches(@"^[A-Z0-9_]+$").WithMessage("Code must be uppercase letters, digits, or underscores.");

        RuleFor(x => x.Route).MaximumLength(120).When(x => x.Route is not null);
        RuleFor(x => x.Icon).MaximumLength(80).When(x => x.Icon is not null);
        RuleFor(x => x.SortOrder).GreaterThanOrEqualTo(0);
    }
}
