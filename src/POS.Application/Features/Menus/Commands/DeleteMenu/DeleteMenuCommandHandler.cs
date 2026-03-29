using MediatR;
using POS.Application.Common;
using POS.Application.Interfaces;
using POS.Domain.Interfaces;

namespace POS.Application.Features.Menus.Commands.DeleteMenu;

public sealed class DeleteMenuCommandHandler(
    IMenuRepository menuRepository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteMenuCommand, Result<bool>>
{
    public async Task<Result<bool>> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
    {
        var menu = await menuRepository.GetByIdAsync(request.Id, cancellationToken);
        if (menu is null)
            return Result<bool>.Failure("Menu not found.");

        menuRepository.Remove(menu);
        await unitOfWork.CommitAsync(cancellationToken);

        return Result<bool>.Success(true);
    }
}
