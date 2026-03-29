using MediatR;
using POS.Application.Common;

namespace POS.Application.Features.Roles.Commands.DeleteRole;

public sealed record DeleteRoleCommand(string Id) : IRequest<Result<bool>>;
