using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Application.DTOs.Auth;
using POS.Application.Features.Auth.Commands.ExternalLogin;
using POS.Application.Features.Auth.Commands.Login;
using POS.Application.Features.Auth.Commands.Register;
using POS.Application.Features.Auth.Queries.GetCurrentUser;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController(IMediator mediator) : ControllerBase
{
    /// <summary>Register a new user account.</summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Authenticate and receive a JWT access token.</summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : Unauthorized(new { error = result.Error });
    }

    /// <summary>Get the currently authenticated user's profile.</summary>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType(typeof(CurrentUserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken ct)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");

        if (userId is null)
            return Unauthorized();

        var result = await mediator.Send(new GetCurrentUserQuery(userId), ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : NotFound(new { error = result.Error });
    }

    /// <summary>Initiate external OAuth login (Google or Facebook).</summary>
    [HttpGet("external-login")]
    public IActionResult ExternalLogin([FromQuery] string provider, [FromQuery] string returnUrl = "/")
    {
        var redirectUrl = Url.Action(nameof(ExternalLoginCallback), "Auth",
            new { returnUrl }, Request.Scheme);

        var properties = new AuthenticationProperties { RedirectUri = redirectUrl };
        return Challenge(properties, provider);
    }

    /// <summary>OAuth callback — exchanges external identity for a JWT.</summary>
    [HttpGet("external-login-callback")]
    public async Task<IActionResult> ExternalLoginCallback(CancellationToken ct)
    {
        var info = await HttpContext.AuthenticateAsync();
        if (!info.Succeeded || info.Principal is null)
            return Unauthorized(new { error = "External authentication failed." });

        var provider    = info.Properties?.Items[".AuthScheme"] ?? string.Empty;
        var providerKey = info.Principal.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        var email       = info.Principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var firstName   = info.Principal.FindFirstValue(ClaimTypes.GivenName) ?? string.Empty;
        var lastName    = info.Principal.FindFirstValue(ClaimTypes.Surname) ?? string.Empty;

        if (string.IsNullOrEmpty(email))
            return BadRequest(new { error = "Email not provided by external provider." });

        var command = new ExternalLoginCommand(provider, providerKey, email, firstName, lastName);
        var result  = await mediator.Send(command, ct);

        return result.IsSuccess
            ? Ok(result.Value)
            : BadRequest(new { error = result.Error });
    }
}
