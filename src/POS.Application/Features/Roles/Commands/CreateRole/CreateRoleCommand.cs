using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Commands.CreateRole;

public sealed record CreateRoleCommand(string Name) : IRequest<Result<RoleDto>>;
