using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;
using POS.Application.Interfaces;

namespace POS.Application.Features.Menus.Queries.GetMenuById;

public sealed class GetMenuByIdQueryHandler(IMenuRepository menuRepository, IMapper mapper)
    : IRequestHandler<GetMenuByIdQuery, Result<MenuDto>>
{
    public async Task<Result<MenuDto>> Handle(GetMenuByIdQuery request, CancellationToken cancellationToken)
    {
        var menu = await menuRepository.GetByIdAsync(request.Id, cancellationToken);
        if (menu is null)
            return Result<MenuDto>.Failure("Menu not found.");

        return Result<MenuDto>.Success(mapper.Map<MenuDto>(menu));
    }
}
