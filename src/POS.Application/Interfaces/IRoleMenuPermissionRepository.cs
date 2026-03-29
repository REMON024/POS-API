using POS.Domain.Entities;
using POS.Domain.Interfaces;
using POS.Shared.Enums;

namespace POS.Application.Interfaces;

public interface IRoleMenuPermissionRepository : IRepository<RoleMenuPermission>
{
    Task<IEnumerable<RoleMenuPermission>> GetByRoleAsync(UserRole role, CancellationToken ct = default);
    Task<IEnumerable<RoleMenuPermission>> GetByMenuIdAsync(Guid menuId, CancellationToken ct = default);
    Task<RoleMenuPermission?> GetByRoleAndMenuAsync(UserRole role, Guid menuId, CancellationToken ct = default);

    /// <summary>Removes all permission rows for a given role (used before bulk re-insert).</summary>
    Task DeleteAllByRoleAsync(UserRole role, CancellationToken ct = default);
}
