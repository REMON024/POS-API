using MediatR;
using POS.Application.Common;

namespace POS.Application.Features.Menus.Commands.DeleteMenu;

public sealed record DeleteMenuCommand(Guid Id) : IRequest<Result<bool>>;
