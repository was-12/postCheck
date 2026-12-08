    using Microsoft.AspNetCore.Identity;
    using postCheck.Interfaces;
    using postCheck.Models;

    namespace postCheck.Services;

    /// <summary>
    /// Uses ASP.NET Core's PBKDF2-HMAC-SHA512 PasswordHasher (per-user random salt,
    /// adaptive iteration count, constant-time comparison, and transparent rehash detection).
    /// </summary>
    public sealed class PasswordHasherService : IPasswordHasher
    {
        private readonly IPasswordHasher<UserModel> _hasher;

        public PasswordHasherService(IPasswordHasher<UserModel> hasher)
        {
            _hasher = hasher;
        }

        public string Hash(UserModel user, string plainTextPassword)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentException.ThrowIfNullOrWhiteSpace(plainTextPassword);
        
            return _hasher.HashPassword(user, plainTextPassword);
        }

        public PasswordVerifyStatus Verify(UserModel user, string plainTextPassword)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (string.IsNullOrWhiteSpace(plainTextPassword) ||
                string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                return PasswordVerifyStatus.Failed;
            }

            PasswordVerificationResult result = _hasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                plainTextPassword);

            return result switch
            {
                PasswordVerificationResult.Success => PasswordVerifyStatus.Success,
                PasswordVerificationResult.SuccessRehashNeeded => PasswordVerifyStatus.SuccessRehashNeeded,
                _ => PasswordVerifyStatus.Failed
            };
        }
    }
