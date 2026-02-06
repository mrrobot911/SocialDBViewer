namespace SocialDBViewer.Infrastructure.Services;

using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Infrastructure.Data;
using SocialDBViewer.Infrastructure.Services;

public class DatabaseInitializer
{
    private readonly SocialDbContext _context;
    private readonly DataSeeder _seeder;

    public DatabaseInitializer(SocialDbContext context, DataSeeder seeder)
    {
        _context = context;
        _seeder = seeder;
    }

    public async Task InitializeAsync(CancellationToken ct = default)
    {
        await _context.Database.MigrateAsync();

        if (!await _context.Users.AnyAsync())
        {
            Console.WriteLine("База пустая → создаём тестовые данные...");
            await _seeder.SeedDataAsync();
        }
    }
}
