using MediatR;
using POS.Application.Common;
using POS.Application.Interfaces;
using POS.Domain.Interfaces;

namespace POS.Application.Features.RoleMenuPermissions.Commands.DeleteRoleMenuPermission;

public sealed class DeleteRoleMenuPermissionCommandHandler(
    IRoleMenuPermissionRepository permissionRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteRoleMenuPermissionCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(
        DeleteRoleMenuPermissionCommand request, CancellationToken cancellationToken)
    {
        var permission = await permissionRepository.GetByIdAsync(request.Id, cancellationToken);
        if (permission is null)
            return Result<bool>.Failure("Permission record not found.");

        permissionRepository.Remove(permission);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
