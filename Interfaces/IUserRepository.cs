using postCheck.Models;

namespace postCheck.Interfaces;

/// <summary>
/// Data-access contract for UserModel.
/// trackChanges = false enables EF Core AsNoTracking() on read-only queries for better performance.
/// CancellationToken allows aborting in-flight DB queries if the HTTP request is cancelled.
/// </summary>
public interface IUserRepository
{
    Task<UserModel?> GetByIdAsync(Guid id, bool trackChanges = false, CancellationToken cancellationToken = default);
    Task<UserModel?> GetByUserNameAsync(string userName, bool trackChanges = false, CancellationToken cancellationToken = default);
    Task<UserModel?> GetByEmailAsync(string email, bool trackChanges = false, CancellationToken cancellationToken = default);
    Task<bool> ExistsByUserNameAsync(string userName, CancellationToken cancellationToken = default);
    Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task AddAsync(UserModel user, CancellationToken cancellationToken = default);
    void Remove(UserModel user);
}
