using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Shared.Enums;

namespace POS.Application.Features.RoleMenuPermissions.Commands.UpsertRoleMenuPermission;

public sealed record UpsertRoleMenuPermissionCommand(
    UserRole Role,
    Guid     MenuId,
    bool     CanView,
    bool     CanCreate,
    bool     CanEdit,
    bool     CanDelete) : IRequest<Result<RoleMenuPermissionDto>>;
