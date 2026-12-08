namespace postCheck.DTOs.Auth;

/// <summary>
/// Safe public representation of an authenticated user.
/// Never includes PasswordHash or internal security fields.
/// </summary>
public sealed record AuthenticatedUserDto
{
    public Guid Id { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public DateTime CreatedAtUtc { get; init; }
}

/// <summary>
/// Token response returned upon successful registration/login.
/// </summary>
public sealed record AuthResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public string TokenType { get; init; } = "Bearer";
    public DateTime ExpiresAtUtc { get; init; }
    public AuthenticatedUserDto User { get; init; } = null!;
}
