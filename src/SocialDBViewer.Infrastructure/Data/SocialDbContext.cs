namespace SocialDBViewer.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.ValueObjects;

public class SocialDbContext : DbContext
{
    public SocialDbContext(DbContextOptions<SocialDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    public DbSet<Friend> Friends => Set<Friend>();

    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasKey(u => u.UserId);
            e.Property(u => u.Name)
                    .HasConversion(
                        v => v.Full,
                        v => FullName.UnsafeCreate(v))
                    .IsRequired()
                    .HasMaxLength(101);
            e.HasIndex(u => u.Name)
                    .HasDatabaseName("ix_users_name");
            e.Property(u => u.DateOfBirth).IsRequired();
            e.Property(u => u.LastVisit).IsRequired();
            e.Property(u => u.Online).IsRequired();
            e.Property(u => u.Gender).IsRequired();
        });

        modelBuilder.Entity<Friend>(e =>
        {
            e.HasKey(f => new { f.FromUserId, f.ToUserId });
            e.HasIndex(f => new { f.ToUserId, f.Status, f.SendDate })
                    .HasDatabaseName("ix_friends_to_status_date");
            e.HasIndex(f => new { f.Status, f.FromUserId, f.ToUserId })
                    .HasDatabaseName("ix_friends_status_from_to");
            e.HasIndex(f => new { f.Status, f.ToUserId, f.FromUserId })
                    .HasDatabaseName("ix_friends_status_to_from");
            e.Property(f => f.Status).IsRequired();
            e.Property(f => f.SendDate).IsRequired();
        });

        modelBuilder.Entity<Message>(e =>
        {
            e.HasKey(m => m.MessageId);
            e.Property(m => m.AuthorId).IsRequired();
            e.Property(m => m.Text).IsRequired().HasMaxLength(1000);
            e.Property(m => m.SendDate).IsRequired();
            e.Property(m => m.Likes).HasColumnType("integer[]");
        });
    }
}
