using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Commands.UpdateRole;

public sealed record UpdateRoleCommand(string Id, string Name) : IRequest<Result<RoleDto>>;
