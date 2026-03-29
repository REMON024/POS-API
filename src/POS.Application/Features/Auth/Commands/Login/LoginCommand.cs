using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Auth;

namespace POS.Application.Features.Auth.Commands.Login;

public sealed record LoginCommand(
    string Email,
    string Password) : IRequest<Result<AuthResponseDto>>;
