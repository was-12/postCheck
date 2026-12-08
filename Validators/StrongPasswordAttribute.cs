using System.ComponentModel.DataAnnotations;

namespace postCheck.Validators;

/// <summary>
/// Enforces industry baseline password strength without silently truncating characters.
/// Checks for uppercase, lowercase, digit, and non-alphanumeric symbol.
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class StrongPasswordAttribute : ValidationAttribute
{
    public int MinimumLength { get; init; } = 8;

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not string password || string.IsNullOrWhiteSpace(password))
        {
            return ValidationResult.Success; // Let [Required] handle missing/empty values
        }

        if (password.Length < MinimumLength)
        {
            return new ValidationResult(
                $"Password must be at least {MinimumLength} characters long.");
        }

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;
        bool hasSpecial = false;

        foreach (char ch in password)
        {
            if (char.IsUpper(ch)) hasUpper = true;
            else if (char.IsLower(ch)) hasLower = true;
            else if (char.IsDigit(ch)) hasDigit = true;
            else if (!char.IsWhiteSpace(ch)) hasSpecial = true;
        }

        if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
        {
            return new ValidationResult(
                "Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");
        }

        return ValidationResult.Success;
    }
}
