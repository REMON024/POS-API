namespace POS.Application.DTOs.Auth;

public record CurrentUserDto(
    string Id,
    string Email,
    string FirstName,
    string LastName,
    IList<string> Roles);
