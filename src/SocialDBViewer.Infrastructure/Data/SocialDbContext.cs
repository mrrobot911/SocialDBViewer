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
                        v => new FullName(v))
                    .IsRequired()
                    .HasMaxLength(101);
            e.Property(u => u.DateOfBirth).IsRequired();
            e.Property(u => u.LastVisit).IsRequired();
            e.Property(u => u.Online).IsRequired();
            e.Property(u => u.Gender).IsRequired();
        });

        modelBuilder.Entity<Friend>(e =>
        {
            e.HasKey(f => new { f.FromUserId, f.ToUserId });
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
