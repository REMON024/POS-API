using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;

namespace POS.Application.Features.Menus.Queries.GetMenuById;

public sealed record GetMenuByIdQuery(Guid Id) : IRequest<Result<MenuDto>>;
