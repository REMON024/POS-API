namespace POS.Application.DTOs.Menus;

public record MenuTreeDto(
    Guid                  Id,
    string                Name,
    string                Code,
    string?               Route,
    string?               Icon,
    int                   SortOrder,
    bool                  IsActive,
    IList<MenuTreeDto>    Children);
