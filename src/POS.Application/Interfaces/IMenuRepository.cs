using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Interfaces;

public interface IMenuRepository : IRepository<Menu>
{
    /// <summary>Returns all menus (flat list) ordered by sort_order.</summary>
    Task<IEnumerable<Menu>> GetAllOrderedAsync(CancellationToken ct = default);

    /// <summary>Returns root menus with their children included (one level deep).</summary>
    Task<IEnumerable<Menu>> GetRootsWithChildrenAsync(CancellationToken ct = default);

    /// <summary>Checks whether a menu code already exists (optionally excluding a given id).</summary>
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken ct = default);
}
