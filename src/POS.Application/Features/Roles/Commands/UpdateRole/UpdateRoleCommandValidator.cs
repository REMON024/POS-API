using FluentValidation;

namespace POS.Application.Features.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Role id is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Role name is required.")
            .MaximumLength(50)
            .Matches(@"^[a-zA-Z0-9_]+$").WithMessage("Role name may only contain letters, digits, and underscores.");
    }
}
