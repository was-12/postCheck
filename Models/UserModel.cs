using System.ComponentModel.DataAnnotations;

namespace postCheck.Models;

public class UserModel
{
    // PRIMARY KEY: Immutable Guid instead of mutable UserName.
    // Issue fixed: Previously user_name was the [Key], meaning renaming a username
    // would break every Post and Like referencing it. Uniqueness of UserName/Email
    // will be enforced via unique indexes in AppDbContext.
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string UserName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    // Issue fixed: Changed DateTime.Now (Local) -> DateTime.UtcNow.
    // PostgreSQL (Npgsql) throws an error if you write Local DateTime to 'timestamp with time zone'.
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string PasswordHash { get; set; } = string.Empty;

    // COLLECTION NAVIGATION PROPERTIES (NOT database columns, NOT foreign keys):
    // These exist only in C# so EF Core can load a user's Posts or Likes (e.g., user.Posts).
    // The actual foreign key columns live on PostModel (UserId) and LikeModel (UserId).
    // Issue fixed: Fixed typo 'ICollections<LikeModel>' -> 'ICollection<LikeModel>'.
    public ICollection<PostModel> Posts { get; set; } = new List<PostModel>();
    public ICollection<LikeModel> Likes { get; set; } = new List<LikeModel>();
}
