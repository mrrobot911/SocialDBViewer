namespace SocialDB.Services
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using SocialDB.Data;

    public class DatabaseInitializer
    {
        private readonly SocialDbContext _context;
        private readonly DataSeeder _dataSeeder;

        public DatabaseInitializer(SocialDbContext context, DataSeeder dataSeeder)
        {
            _context = context;
            _dataSeeder = dataSeeder;
        }

        public async Task InitializeAsync()
        {
            // Apply migrations
            await _context.Database.MigrateAsync();

            // Check if database is empty
            if (!await _context.Users.AnyAsync())
            {
                Console.WriteLine("База данных пустая. Генерируем тестовые данные...");
                await _dataSeeder.SeedDataAsync();
            }
        }
    }
}