using postCheck.Models;

namespace postCheck.Interfaces;

/// <summary>
/// Data-access contract for LikeModel (unique User + Post pairs).
/// </summary>
public interface ILikeRepository
{
        Task<LikeModel?> GetAsync(Guid userId, Guid postId, CancellationToken cancellationToken = default);
        Task<bool> ExistsAsync(Guid userId, Guid postId, CancellationToken cancellationToken = default);
        Task<int> GetCountByPostIdAsync(Guid postId, CancellationToken cancellationToken = default);
        Task AddAsync(LikeModel like, CancellationToken cancellationToken = default);
        void Remove(LikeModel like);
}
