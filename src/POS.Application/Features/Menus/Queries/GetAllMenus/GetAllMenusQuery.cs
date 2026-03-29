using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;

namespace POS.Application.Features.Menus.Queries.GetAllMenus;

public sealed record GetAllMenusQuery : IRequest<Result<IList<MenuDto>>>;
