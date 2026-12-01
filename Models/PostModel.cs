using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace postCheck.Models;

public class PostModel
{
    // PRIMARY KEY: Unique identifier for this post in the 'Posts' table.
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    // Added timestamp (UTC) so posts can be sorted chronologically in feeds.
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // FOREIGN KEY (ACTUAL DATABASE COLUMN):
    // Stores the Id of the UserModel who created this post (matches UserModel.Id).
    public Guid UserId { get; set; }

    // REFERENCE NAVIGATION PROPERTY (NOT a database column):
    // Lets you access the author object in C# (e.g., post.User.UserName).
    // [ForeignKey(nameof(UserId))] tells EF Core: "Use the 'UserId' column above
    // to load this 'User' object instead of creating an extra shadow column."
    [ForeignKey(nameof(UserId))]
    public UserModel User { get; set; } = null!;

    // COLLECTION NAVIGATION PROPERTY (NOT a database column):
    // Represents all LikeModel rows pointing to this post (e.g., post.Likes.Count).
    public ICollection<LikeModel> Likes { get; set; } = new List<LikeModel>();
}
