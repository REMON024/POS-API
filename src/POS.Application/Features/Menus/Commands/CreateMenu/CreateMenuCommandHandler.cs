using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;
using POS.Application.Interfaces;
using POS.Domain.Entities;
using POS.Domain.Interfaces;

namespace POS.Application.Features.Menus.Commands.CreateMenu;

public sealed class CreateMenuCommandHandler(
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<CreateMenuCommand, Result<MenuDto>>
{
    public async Task<Result<MenuDto>> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
    {
        if (await menuRepository.CodeExistsAsync(request.Code, null, cancellationToken))
            return Result<MenuDto>.Failure($"Menu code '{request.Code}' is already in use.");

        var menu = new Menu
        {
            Name      = request.Name,
            Code      = request.Code.ToUpper(),
            Route     = request.Route,
            Icon      = request.Icon,
            ParentId  = request.ParentId,
            SortOrder = request.SortOrder
        };

        await menuRepository.AddAsync(menu, cancellationToken);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<MenuDto>.Success(mapper.Map<MenuDto>(menu));
    }
}
