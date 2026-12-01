using Microsoft.EntityFrameworkCore;
using postCheck.Models;

namespace postCheck.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<UserModel> Users => Set<UserModel>();
    public DbSet<PostModel> Posts => Set<PostModel>();
    public DbSet<LikeModel> Likes => Set<LikeModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ----------------------------------------------------
        // 1. UserModel Configuration
        // ----------------------------------------------------
        modelBuilder.Entity<UserModel>(entity =>
        {
            entity.Property(u => u.UserName).HasMaxLength(50).IsRequired();
            entity.Property(u => u.Email).HasMaxLength(254).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();

            // Enforce uniqueness in PostgreSQL (since Id is an immutable Guid).
            entity.HasIndex(u => u.UserName)
                .IsUnique()
                .HasDatabaseName("ux_users_username");

            entity.HasIndex(u => u.Email)
                .IsUnique()
                .HasDatabaseName("ux_users_email");
        });

        // ----------------------------------------------------
        // 2. PostModel Configuration
        // ----------------------------------------------------
        modelBuilder.Entity<PostModel>(entity =>
        {
            entity.Property(p => p.Title).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Content).HasMaxLength(4000).IsRequired();

            // A Post belongs to one User; a User can have many Posts.
            entity.HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Speeds up user profile post feeds ("all posts by user, newest first").
            entity.HasIndex(p => new { p.UserId, p.CreatedAtUtc })
                .HasDatabaseName("ix_posts_user_created_at");

            // Speeds up global timeline feeds ("newest posts across all users").
            entity.HasIndex(p => p.CreatedAtUtc)
                .HasDatabaseName("ix_posts_created_at");
        });

        // ----------------------------------------------------
        // 3. LikeModel Configuration
        // ----------------------------------------------------
        modelBuilder.Entity<LikeModel>(entity =>
        {
            // Composite unique index guarantees 1 like per (User, Post) at the DB level.
            entity.HasIndex(l => new { l.UserId, l.PostId })
                .IsUnique()
                .HasDatabaseName("ux_likes_user_post");

            // Supports fast COUNT(*) / lookups of all likes for a given Post.
            entity.HasIndex(l => l.PostId)
                .HasDatabaseName("ix_likes_post_id");

            // Restrict on User -> Likes prevents multi-cascade-path conflicts.
            entity.HasOne(l => l.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Cascade on Post -> Likes cleans up likes automatically if a post is deleted.
            entity.HasOne(l => l.Post)
                .WithMany(p => p.Likes)
                .HasForeignKey(l => l.PostId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
