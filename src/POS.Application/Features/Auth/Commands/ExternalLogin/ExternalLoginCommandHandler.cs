using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Auth;
using POS.Application.Interfaces;
using POS.Application.Settings;
using POS.Domain.Entities;

namespace POS.Application.Features.Auth.Commands.ExternalLogin;

public sealed class ExternalLoginCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService) : IRequestHandler<ExternalLoginCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(ExternalLoginCommand request, CancellationToken cancellationToken)
    {
        // Check if user already linked this external login
        var user = await userManager.FindByLoginAsync(request.Provider, request.ProviderKey);

        if (user is null)
        {
            // Try to find by email
            user = await userManager.FindByEmailAsync(request.Email);

            if (user is null)
            {
                // Create new user from external provider
                user = new ApplicationUser
                {
                    UserName  = request.Email,
                    Email     = request.Email,
                    FirstName = request.FirstName,
                    LastName  = request.LastName,
                    EmailConfirmed = true
                };

                var createResult = await userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                    return Result<AuthResponseDto>.Failure(
                        string.Join("; ", createResult.Errors.Select(e => e.Description)));

                await userManager.AddToRoleAsync(user, "Cashier");
            }

            // Link the external login to this user
            var loginInfo = new UserLoginInfo(request.Provider, request.ProviderKey, request.Provider);
            var addLoginResult = await userManager.AddLoginAsync(user, loginInfo);
            if (!addLoginResult.Succeeded)
                return Result<AuthResponseDto>.Failure(
                    string.Join("; ", addLoginResult.Errors.Select(e => e.Description)));
        }

        if (!user.IsActive)
            return Result<AuthResponseDto>.Failure("Account is disabled.");

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtService.GenerateToken(user, roles);
        var expiresAt = DateTime.UtcNow.AddMinutes(JwtSettings.DefaultExpiryFallback);

        return Result<AuthResponseDto>.Success(new AuthResponseDto(
            token, expiresAt, user.Id, user.Email!, roles));
    }
}
