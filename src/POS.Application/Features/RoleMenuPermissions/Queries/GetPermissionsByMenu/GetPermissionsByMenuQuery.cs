using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;

namespace POS.Application.Features.RoleMenuPermissions.Queries.GetPermissionsByMenu;

public sealed record GetPermissionsByMenuQuery(Guid MenuId) : IRequest<Result<IList<RoleMenuPermissionDto>>>;
