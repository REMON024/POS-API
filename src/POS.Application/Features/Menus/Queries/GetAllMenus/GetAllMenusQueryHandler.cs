using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;
using POS.Application.Interfaces;

namespace POS.Application.Features.Menus.Queries.GetAllMenus;

public sealed class GetAllMenusQueryHandler(IMenuRepository menuRepository, IMapper mapper)
    : IRequestHandler<GetAllMenusQuery, Result<IList<MenuDto>>>
{
    public async Task<Result<IList<MenuDto>>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
    {
        var menus = await menuRepository.GetAllOrderedAsync(cancellationToken);
        return Result<IList<MenuDto>>.Success(mapper.Map<IList<MenuDto>>(menus));
    }
}
