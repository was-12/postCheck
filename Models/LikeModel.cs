using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace postCheck.Models;

public class LikeModel
{
    // PRIMARY KEY: Unique identifier for this like record.
    // Note: In AppDbContext (Chunk 2), we will also add a unique index on (UserId, PostId)
    // so the same user cannot like the same post more than once.
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    // Issue fixed: Use DateTime.UtcNow instead of uninitialized/local DateTime for PostgreSQL.
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    // FOREIGN KEY #1 (ACTUAL DATABASE COLUMN):
    // Stores the Id of the UserModel who clicked Like.
    public Guid UserId { get; set; }

    // FOREIGN KEY #2 (ACTUAL DATABASE COLUMN):
    // Stores the Id of the PostModel that was liked.
    public Guid PostId { get; set; }

    // REFERENCE NAVIGATION PROPERTIES (NOT database columns):
    // Issue fixed: Removed duplicate 'userid_as_foreign_key' and 'postid_as_foreign_key'
    // properties—having 4 navigations for 2 relationships would make EF Core generate
    // extra duplicate FK columns in PostgreSQL.
    // Also initialized with '= null!;' to eliminate C# nullable warnings (CS8618).
    [ForeignKey(nameof(UserId))]
    public UserModel User { get; set; } = null!;

    [ForeignKey(nameof(PostId))]
    public PostModel Post { get; set; } = null!;
}
