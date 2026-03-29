namespace POS.Application.DTOs.Auth;

public record AuthResponseDto(
    string AccessToken,
    DateTime ExpiresAt,
    string UserId,
    string Email,
    IList<string> Roles);
