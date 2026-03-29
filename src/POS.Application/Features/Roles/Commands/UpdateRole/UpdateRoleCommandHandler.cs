using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Commands.UpdateRole;

public sealed class UpdateRoleCommandHandler(RoleManager<IdentityRole> roleManager)
    : IRequestHandler<UpdateRoleCommand, Result<RoleDto>>
{
    public async Task<Result<RoleDto>> Handle(UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id);
        if (role is null)
            return Result<RoleDto>.Failure("Role not found.");

        var existing = await roleManager.FindByNameAsync(request.Name);
        if (existing is not null && existing.Id != request.Id)
            return Result<RoleDto>.Failure($"Role '{request.Name}' already exists.");

        role.Name = request.Name;
        var result = await roleManager.UpdateAsync(role);

        if (!result.Succeeded)
            return Result<RoleDto>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));

        return Result<RoleDto>.Success(new RoleDto(role.Id, role.Name!));
    }
}
