using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;

namespace POS.Application.Features.Menus.Commands.UpdateMenu;

public sealed record UpdateMenuCommand(
    Guid    Id,
    string  Name,
    string  Code,
    string? Route,
    string? Icon,
    Guid?   ParentId,
    int     SortOrder,
    bool    IsActive) : IRequest<Result<MenuDto>>;
