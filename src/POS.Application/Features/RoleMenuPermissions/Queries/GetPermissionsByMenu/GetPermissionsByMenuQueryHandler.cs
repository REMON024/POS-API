using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Application.Interfaces;

namespace POS.Application.Features.RoleMenuPermissions.Queries.GetPermissionsByMenu;

public sealed class GetPermissionsByMenuQueryHandler(
    IRoleMenuPermissionRepository permissionRepository,
    IMapper mapper) : IRequestHandler<GetPermissionsByMenuQuery, Result<IList<RoleMenuPermissionDto>>>
{
    public async Task<Result<IList<RoleMenuPermissionDto>>> Handle(
        GetPermissionsByMenuQuery request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.GetByMenuIdAsync(request.MenuId, cancellationToken);
        return Result<IList<RoleMenuPermissionDto>>.Success(
            mapper.Map<IList<RoleMenuPermissionDto>>(permissions));
    }
}
