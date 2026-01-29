namespace SocialDBViewer.Infrastructure.Data;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

public class SocialDbContextFactory
    : IDesignTimeDbContextFactory<SocialDbContext>
{
    public SocialDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SocialDbContext>();

        optionsBuilder.UseNpgsql(
            "Host=localhost;Port=5432;Database=SocialDB;Username=postgres;Password=postgres");

        return new SocialDbContext(optionsBuilder.Options);
    }
}
