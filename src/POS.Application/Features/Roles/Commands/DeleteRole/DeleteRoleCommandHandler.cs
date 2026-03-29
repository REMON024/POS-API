using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;

namespace POS.Application.Features.Roles.Commands.DeleteRole;

public sealed class DeleteRoleCommandHandler(RoleManager<IdentityRole> roleManager)
    : IRequestHandler<DeleteRoleCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await roleManager.FindByIdAsync(request.Id);
        if (role is null)
            return Result<bool>.Failure("Role not found.");

        var result = await roleManager.DeleteAsync(role);

        return result.Succeeded
            ? Result<bool>.Success(true)
            : Result<bool>.Failure(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
