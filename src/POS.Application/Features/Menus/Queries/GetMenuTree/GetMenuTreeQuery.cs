using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;

namespace POS.Application.Features.Menus.Queries.GetMenuTree;

public sealed record GetMenuTreeQuery : IRequest<Result<IList<MenuTreeDto>>>;
