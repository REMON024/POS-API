using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Queries.GetRoleById;

public sealed class GetRoleByIdQueryHandler(RoleManager<IdentityRole> roleManager)
    : IRequestHandler<GetRoleByIdQuery, Result<RoleDto>>
{
    public async Task<Result<RoleDto>> Handle(GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id);
        if (role is null)
            return Result<RoleDto>.Failure("Role not found.");

        return Result<RoleDto>.Success(new RoleDto(role.Id, role.Name!));
    }
}
