using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Auth;
using POS.Application.Interfaces;
using POS.Application.Settings;
using POS.Domain.Entities;

namespace POS.Application.Features.Auth.Commands.Login;

public sealed class LoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService) : IRequestHandler<LoginCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null || !await userManager.CheckPasswordAsync(user, request.Password))
            return Result<AuthResponseDto>.Failure("Invalid email or password.");

        if (!user.IsActive)
            return Result<AuthResponseDto>.Failure("Account is disabled.");

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtService.GenerateToken(user, roles);
        var expiresAt = DateTime.UtcNow.AddMinutes(JwtSettings.DefaultExpiryFallback);

        return Result<AuthResponseDto>.Success(new AuthResponseDto(
            token, expiresAt, user.Id, user.Email!, roles));
    }
}
