using System.ComponentModel.DataAnnotations;

namespace postCheck.DTOs.Auth;

/// <summary>
/// Input contract for user login. Accepts either username or email in EmailOrUserName.
/// Password omits complexity regex on login so policy updates never block existing accounts.
/// </summary>
public sealed record LoginRequest
{
    [Required]
    [StringLength(254, MinimumLength = 3)]
    public string EmailOrUserName { get; init; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}
