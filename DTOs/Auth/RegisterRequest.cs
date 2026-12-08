using System.ComponentModel.DataAnnotations;
using postCheck.Validators;

namespace postCheck.DTOs.Auth;

/// <summary>
/// Input contract for registering a new user.
/// Intentionally excludes Id, CreatedAtUtc, and PasswordHash to prevent over-posting / mass-assignment.
/// </summary>
public sealed record RegisterRequest
{
    [Required]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
    [RegularExpression("^[a-zA-Z0-9_]+$", ErrorMessage = "Username may only contain letters, numbers, and underscores.")]
    public string UserName { get; init; } = string.Empty;

    [Required]
    [EmailAddress(ErrorMessage = "A valid email address is required.")]
    [StringLength(254, ErrorMessage = "Email cannot exceed 254 characters.")]
    public string Email { get; init; } = string.Empty;

    [Required]
    [StringLength(128, MinimumLength = 8, ErrorMessage = "Password must be between 8 and 128 characters.")]
    [StrongPassword(MinimumLength = 8)]
    public string Password { get; init; } = string.Empty;
}
