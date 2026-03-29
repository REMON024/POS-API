using AutoMapper;
using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Menus;
using POS.Application.Interfaces;
using POS.Domain.Interfaces;

namespace POS.Application.Features.Menus.Commands.UpdateMenu;

public sealed class UpdateMenuCommandHandler(
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<UpdateMenuCommand, Result<MenuDto>>
{
    public async Task<Result<MenuDto>> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await menuRepository.GetByIdAsync(request.Id, cancellationToken);
        if (menu is null)
            return Result<MenuDto>.Failure("Menu not found.");

        if (await menuRepository.CodeExistsAsync(request.Code, request.Id, cancellationToken))
            return Result<MenuDto>.Failure($"Menu code '{request.Code}' is already in use.");

        menu.Name      = request.Name;
        menu.Code      = request.Code.ToUpper();
        menu.Route     = request.Route;
        menu.Icon      = request.Icon;
        menu.ParentId  = request.ParentId;
        menu.SortOrder = request.SortOrder;
        menu.IsActive  = request.IsActive;

        menuRepository.Update(menu);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<MenuDto>.Success(mapper.Map<MenuDto>(menu));
    }
}
