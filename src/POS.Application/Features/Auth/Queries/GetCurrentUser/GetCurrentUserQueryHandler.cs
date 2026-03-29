using MediatR;
using Microsoft.AspNetCore.Identity;
using POS.Application.Common;
using POS.Application.DTOs.Auth;
using POS.Domain.Entities;

namespace POS.Application.Features.Auth.Queries.GetCurrentUser;

public sealed class GetCurrentUserQueryHandler(
    UserManager<ApplicationUser> userManager)
    : IRequestHandler<GetCurrentUserQuery, Result<CurrentUserDto>>
{
    public async Task<Result<CurrentUserDto>> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
            return Result<CurrentUserDto>.Failure("User not found.");

        var roles = await userManager.GetRolesAsync(user);

        return Result<CurrentUserDto>.Success(new CurrentUserDto(
            user.Id,
            user.Email!,
            user.FirstName,
            user.LastName,
            roles));
    }
}
