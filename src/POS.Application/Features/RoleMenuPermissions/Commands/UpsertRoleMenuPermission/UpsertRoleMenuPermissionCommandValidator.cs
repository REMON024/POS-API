using FluentValidation;

namespace POS.Application.Features.RoleMenuPermissions.Commands.UpsertRoleMenuPermission;

public sealed class UpsertRoleMenuPermissionCommandValidator
    : AbstractValidator<UpsertRoleMenuPermissionCommand>
{
    public UpsertRoleMenuPermissionCommandValidator()
    {
        RuleFor(x => x.MenuId).NotEmpty().WithMessage("MenuId is required.");
        RuleFor(x => x.Role).IsInEnum().WithMessage("Invalid role value.");
    }
}
