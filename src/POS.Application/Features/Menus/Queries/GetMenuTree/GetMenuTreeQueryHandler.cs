using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;
using POS.Application.Interfaces;

namespace POS.Application.Features.Menus.Queries.GetMenuTree;

public sealed class GetMenuTreeQueryHandler(IMenuRepository menuRepository, IMapper mapper)
    : IRequestHandler<GetMenuTreeQuery, Result<IList<MenuTreeDto>>>
{
    public async Task<Result<IList<MenuTreeDto>>> Handle(GetMenuTreeQuery request, CancellationToken cancellationToken)
    {
        var roots = await menuRepository.GetRootsWithChildrenAsync(cancellationToken);
        return Result<IList<MenuTreeDto>>.Success(mapper.Map<IList<MenuTreeDto>>(roots));
    }
}
