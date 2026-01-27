namespace SocialDB.Data
{
    using Microsoft.EntityFrameworkCore;
    using SocialDB.Models;

    public class SocialDbContext : DbContext
    {
        public SocialDbContext(DbContextOptions<SocialDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Friend> Friends { get; set; }

        public DbSet<Message> Messages { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.UserId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.DateOfBirth).IsRequired();
                entity.Property(e => e.LastVisit).IsRequired();
                entity.Property(e => e.Online).IsRequired();
                entity.Property(e => e.Gender).IsRequired();
            });

            modelBuilder.Entity<Friend>(entity =>
            {
                entity.HasKey(e => new { e.FromUserId, e.ToUserId });
                entity.Property(e => e.Status).IsRequired();
                entity.Property(e => e.SendDate).IsRequired();
            });

            modelBuilder.Entity<Message>(entity =>
            {
                entity.HasKey(e => e.MessageId);
                entity.Property(e => e.AuthorId).IsRequired();
                entity.Property(e => e.Text).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.SendDate).IsRequired();
                entity.Property(e => e.Likes).HasColumnType("integer[]");
            });
        }
    }
}