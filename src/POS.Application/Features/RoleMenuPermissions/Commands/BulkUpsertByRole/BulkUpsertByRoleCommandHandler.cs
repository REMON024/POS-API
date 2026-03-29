using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.RoleMenuPermissions;
using POS.Application.Interfaces;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Features.RoleMenuPermissions.Commands.BulkUpsertByRole;

public sealed class BulkUpsertByRoleCommandHandler(
    IRoleMenuPermissionRepository permissionRepository,
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<BulkUpsertByRoleCommand, Result<IList<RoleMenuPermissionDto>>>
{
    public async Task<Result<IList<RoleMenuPermissionDto>>> Handle(
        BulkUpsertByRoleCommand request, CancellationToken cancellationToken)
    {
        // Validate all menu ids exist
        var menuIds   = request.Permissions.Select(p => p.MenuId).Distinct().ToList();
        var menuItems = new List<Menu>();
        foreach (var menuId in menuIds)
        {
            var menu = await menuRepository.GetByIdAsync(menuId, cancellationToken);
            if (menu is null)
                return Result<IList<RoleMenuPermissionDto>>.Failure($"Menu '{menuId}' not found.");
            menuItems.Add(menu);
        }

        // Remove all existing permissions for this role, then re-insert
        await permissionRepository.DeleteAllByRoleAsync(request.Role, cancellationToken);

        var created = new List<RoleMenuPermission>();
        var menuLookup = menuItems.ToDictionary(m => m.Id);

        foreach (var item in request.Permissions)
        {
            var permission = new RoleMenuPermission
            {
                Role      = request.Role,
                MenuId    = item.MenuId,
                CanView   = item.CanView,
                CanCreate = item.CanCreate,
                CanEdit   = item.CanEdit,
                CanDelete = item.CanDelete,
                Menu      = menuLookup[item.MenuId]
            };
            await permissionRepository.AddAsync(permission, cancellationToken);
            created.Add(permission);
        }

        await unitOfWork.CommitAsync(cancellationToken);

        return Result<IList<RoleMenuPermissionDto>>.Success(
            mapper.Map<IList<RoleMenuPermissionDto>>(created));
    }
}
