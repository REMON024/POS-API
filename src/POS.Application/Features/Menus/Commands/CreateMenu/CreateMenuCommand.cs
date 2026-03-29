using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;

namespace POS.Application.Features.Menus.Commands.CreateMenu;

public sealed record CreateMenuCommand(
    string  Name,
    string  Code,
    string? Route,
    string? Icon,
    Guid?   ParentId,
    int     SortOrder = 0) : IRequest<Result<MenuDto>>;
