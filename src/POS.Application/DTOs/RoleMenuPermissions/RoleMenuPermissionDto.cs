namespace POS.Application.DTOs.RoleMenuPermissions;

public record RoleMenuPermissionDto(
    Guid   Id,
    string Role,
    Guid   MenuId,
    string MenuName,
    string MenuCode,
    bool   CanView,
    bool   CanCreate,
    bool   CanEdit,
    bool   CanDelete);
