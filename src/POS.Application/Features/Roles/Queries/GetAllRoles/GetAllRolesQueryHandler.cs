using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Queries.GetAllRoles;

public sealed class GetAllRolesQueryHandler(RoleManager<IdentityRole> roleManager)
    : IRequestHandler<GetAllRolesQuery, Result<IList<RoleDto>>>
{
    public async Task<Result<IList<RoleDto>>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var roles = await roleManager.Roles
            .OrderBy(r => r.Name)
            .Select(r => new RoleDto(r.Id, r.Name!))
            .ToListAsync(cancellationToken);

        return Result<IList<RoleDto>>.Success(roles);
    }
}
