using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Commands.CreateRole;

public sealed class CreateRoleCommandHandler(RoleManager<IdentityRole> roleManager)
    : IRequestHandler<CreateRoleCommand, Result<RoleDto>>
{
    public async Task<Result<RoleDto>> Handle(CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (await roleManager.RoleExistsAsync(request.Name))
            return Result<RoleDto>.Failure($"Role '{request.Name}' already exists.");

        var role   = new IdentityRole(request.Name);
        var result = await roleManager.CreateAsync(role);

        if (!result.Succeeded)
            return Result<RoleDto>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<RoleDto>.Success(new RoleDto(role.Id, role.Name!));
    }
}
