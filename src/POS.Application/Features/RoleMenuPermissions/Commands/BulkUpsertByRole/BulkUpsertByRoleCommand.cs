using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Shared.Enums;

namespace POS.Application.Features.RoleMenuPermissions.Commands.BulkUpsertByRole;

public sealed record BulkUpsertByRoleCommand(
    UserRole                      Role,
    IList<BulkPermissionItemDto>  Permissions) : IRequest<Result<IList<RoleMenuPermissionDto>>>;
