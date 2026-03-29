using MediatR;
using POS.Application.Common;
using POS.Application.DTOs.Auth;

namespace POS.Application.Features.Auth.Commands.ExternalLogin;

public sealed record ExternalLoginCommand(
    string Provider,
    string ProviderKey,
    string Email,
    string FirstName,
    string LastName) : IRequest<Result<AuthResponseDto>>;
