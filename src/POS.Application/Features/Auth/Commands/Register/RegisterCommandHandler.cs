using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Auth;
using POS.Application.Interfaces;
using POS.Application.Settings;
using POS.Domain.Entities;

namespace POS.Application.Features.Auth.Commands.Register;

public sealed class RegisterCommandHandler(
    UserManager<ApplicationUser> userManager,
    IJwtService jwtService) : IRequestHandler<RegisterCommand, Result<AuthResponseDto>>
{
    public async Task<Result<AuthResponseDto>> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existing = await userManager.FindByEmailAsync(request.Email);
        if (existing is not null)
            return Result<AuthResponseDto>.Failure("Email is already in use.");

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
            return Result<AuthResponseDto>.Failure(
                string.Join("; ", result.Errors.Select(e => e.Description)));

        await userManager.AddToRoleAsync(user, "Cashier");

        var roles = await userManager.GetRolesAsync(user);
        var token = jwtService.GenerateToken(user, roles);
        var expiresAt = DateTime.UtcNow.AddMinutes(JwtSettings.DefaultExpiryFallback);

        return Result<AuthResponseDto>.Success(new AuthResponseDto(
            token, expiresAt, user.Id, user.Email!, roles));
    }
}
