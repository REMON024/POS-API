using MediatR;
using POS.Application.Common;

namespace POS.Application.Features.RoleMenuPermissions.Commands.DeleteRoleMenuPermission;

public sealed record DeleteRoleMenuPermissionCommand(Guid Id) : IRequest<Result<bool>>;
