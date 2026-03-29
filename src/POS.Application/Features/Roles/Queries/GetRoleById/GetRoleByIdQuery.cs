using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Roles;

namespace POS.Application.Features.Roles.Queries.GetRoleById;

public sealed record GetRoleByIdQuery(string Id) : IRequest<Result<RoleDto>>;
