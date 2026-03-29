namespace POS.Application.DTOs.RoleMenuPermissions;

public record BulkPermissionItemDto(
    Guid MenuId,
    bool CanView,
    bool CanCreate,
    bool CanEdit,
    bool CanDelete);
