using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Application.Interfaces;

namespace POS.Application.Features.RoleMenuPermissions.Queries.GetPermissionsByRole;

public sealed class GetPermissionsByRoleQueryHandler(
    IRoleMenuPermissionRepository permissionRepository,
    IMapper mapper) : IRequestHandler<GetPermissionsByRoleQuery, Result<IList<RoleMenuPermissionDto>>>
{
    public async Task<Result<IList<RoleMenuPermissionDto>>> Handle(
        GetPermissionsByRoleQuery request, CancellationToken cancellationToken)
    {
        var permissions = await permissionRepository.GetByRoleAsync(request.Role, cancellationToken);
        return Result<IList<RoleMenuPermissionDto>>.Success(
            mapper.Map<IList<RoleMenuPermissionDto>>(permissions));
    }
}
