using FluentValidation;

namespace POS.Application.Features.RoleMenuPermissions.Commands.BulkUpsertByRole;

public sealed class BulkUpsertByRoleCommandValidator : AbstractValidator<BulkUpsertByRoleCommand>
{
    public BulkUpsertByRoleCommandValidator()
    {
        RuleFor(x => x.Role).IsInEnum().WithMessage("Invalid role value.");

        RuleFor(x => x.Permissions)
            .NotNull().WithMessage("Permissions list is required.")
            .NotEmpty().WithMessage("At least one permission entry is required.");

        RuleForEach(x => x.Permissions)
            .ChildRules(item =>
                item.RuleFor(p => p.MenuId).NotEmpty().WithMessage("Each item must have a valid MenuId."));
    }
}
