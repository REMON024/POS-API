using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Auth;

namespace POS.Application.Features.Auth.Queries.GetCurrentUser;

public sealed record GetCurrentUserQuery(string UserId) : IRequest<Result<CurrentUserDto>>;
