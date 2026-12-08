using postCheck.Models;

namespace postCheck.Interfaces;

public enum PasswordVerifyStatus
{
    Failed = 0,
    Success = 1,
    SuccessRehashNeeded = 2
}

/// <summary>
/// Abstraction for salted, adaptive password hashing and constant-time verification.
/// </summary>
public interface IPasswordHasher
{
    string Hash(UserModel user, string plainTextPassword);
    PasswordVerifyStatus Verify(UserModel user, string plainTextPassword);
}
