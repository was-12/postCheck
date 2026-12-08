using Microsoft.EntityFrameworkCore;
using postCheck.Data;
using postCheck.Interfaces;
using postCheck.Models;

namespace postCheck.Repository;

/// <summary>
/// EF Core implementation of IUserRepository.
/// Queries normalize UserName/Email so lookups stay case-insensitive and align with unique indexes.
/// Persistence is deferred to IUnitOfWork.SaveChangesAsync().
/// </summary>
public sealed class UserRepository : IUserRepository
{
    private readonly AppDbContext _dbContext;

    public UserRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<UserModel?> GetByIdAsync(
        Guid id,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
    {
        return UsersQuery(trackChanges)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
    }

    public Task<UserModel?> GetByUserNameAsync(
        string userName,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
    {
        string normalized = Normalize(userName, nameof(userName));
        return UsersQuery(trackChanges)
            .FirstOrDefaultAsync(u => u.UserName == normalized, cancellationToken);
    }

    public Task<UserModel?> GetByEmailAsync(
        string email,
        bool trackChanges = false,
        CancellationToken cancellationToken = default)
    {
        string normalized = Normalize(email, nameof(email));
        return UsersQuery(trackChanges)
            .FirstOrDefaultAsync(u => u.Email == normalized, cancellationToken);
    }

    public Task<bool> ExistsByUserNameAsync(
        string userName,
        CancellationToken cancellationToken = default)
    {
        string normalized = Normalize(userName, nameof(userName));
        return _dbContext.Users
            .AsNoTracking()
            .AnyAsync(u => u.UserName == normalized, cancellationToken);
    }

    public Task<bool> ExistsByEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        string normalized = Normalize(email, nameof(email));
        return _dbContext.Users
            .AsNoTracking()
            .AnyAsync(u => u.Email == normalized, cancellationToken);
    }

    public async Task AddAsync(UserModel user, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(user);

        user.UserName = Normalize(user.UserName, nameof(user.UserName));
        user.Email = Normalize(user.Email, nameof(user.Email));

        await _dbContext.Users.AddAsync(user, cancellationToken);
    }

    public void Remove(UserModel user)
    {
        ArgumentNullException.ThrowIfNull(user);
        _dbContext.Users.Remove(user);
    }

    private IQueryable<UserModel> UsersQuery(bool trackChanges) =>
        trackChanges ? _dbContext.Users : _dbContext.Users.AsNoTracking();

    private static string Normalize(string value, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        return value.Trim().ToLowerInvariant();
    }
}
