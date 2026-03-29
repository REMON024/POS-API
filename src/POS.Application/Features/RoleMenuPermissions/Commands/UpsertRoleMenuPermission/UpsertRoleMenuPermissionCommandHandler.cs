using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Application.Interfaces;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Features.RoleMenuPermissions.Commands.UpsertRoleMenuPermission;

public sealed class UpsertRoleMenuPermissionCommandHandler(
    IRoleMenuPermissionRepository permissionRepository,
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpsertRoleMenuPermissionCommand, Result<RoleMenuPermissionDto>>
{
    public async Task<Result<RoleMenuPermissionDto>> Handle(
        UpsertRoleMenuPermissionCommand request, CancellationToken cancellationToken)
    {
        var menu = await menuRepository.GetByIdAsync(request.MenuId, cancellationToken);
        if (menu is null)
            return Result<RoleMenuPermissionDto>.Failure("Menu not found.");

        var existing = await permissionRepository
            .GetByRoleAndMenuAsync(request.Role, request.MenuId, cancellationToken);

        if (existing is not null)
        {
            existing.CanView   = request.CanView;
            existing.CanCreate = request.CanCreate;
            existing.CanEdit   = request.CanEdit;
            existing.CanDelete = request.CanDelete;
            existing.UpdatedAt = DateTime.UtcNow;
            permissionRepository.Update(existing);
        }
        else
        {
            existing = new RoleMenuPermission
            {
                Role      = request.Role,
                MenuId    = request.MenuId,
                CanView   = request.CanView,
                CanCreate = request.CanCreate,
                CanEdit   = request.CanEdit,
                CanDelete = request.CanDelete
            };
            await permissionRepository.AddAsync(existing, cancellationToken);
        }

        await unitOfWork.CommitAsync(cancellationToken);

        // Re-load with navigation so mapper gets MenuName/MenuCode
        existing.Menu = menu;
        return Result<RoleMenuPermissionDto>.Success(mapper.Map<RoleMenuPermissionDto>(existing));
    }
}
