using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Shared.Enums;

namespace POS.Application.Features.RoleMenuPermissions.Queries.GetPermissionsByRole;

public sealed record GetPermissionsByRoleQuery(UserRole Role) : IRequest<Result<IList<RoleMenuPermissionDto>>>;
