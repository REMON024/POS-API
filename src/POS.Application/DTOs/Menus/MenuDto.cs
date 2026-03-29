namespace POS.Application.DTOs.Menus;

public record MenuDto(
    Guid     Id,
    string   Name,
    string   Code,
    string?  Route,
    string?  Icon,
    Guid?    ParentId,
    int      SortOrder,
    bool     IsActive,
    DateTime CreatedAt);
