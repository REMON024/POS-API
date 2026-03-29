using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Auth;

namespace POS.Application.Features.Auth.Commands.Register;

public sealed record RegisterCommand(
    string FirstName,
    string LastName,
    string Email,
    string Password) : IRequest<Result<AuthResponseDto>>;
