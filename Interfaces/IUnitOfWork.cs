namespace postCheck.Interfaces;

/// <summary>
/// Coordinates atomic persistence across one or more repositories.
/// Repositories stage changes; Services call SaveChangesAsync once when ready.
/// </summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
