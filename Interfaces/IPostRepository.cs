using postCheck.Models;

namespace postCheck.Interfaces;

/// <summary>
/// Data-access contract for PostModel, supporting paginated feeds and author lookups.
/// </summary>
public interface IPostRepository
{
    Task<PostModel?> GetByIdAsync(Guid id, bool trackChanges = false, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PostModel>> GetFeedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PostModel>> GetByUserIdAsync(Guid userId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> CountAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(PostModel post, CancellationToken cancellationToken = default);
    void Remove(PostModel post);
}
