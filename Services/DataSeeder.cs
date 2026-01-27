namespace SocialDB.Services
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.EntityFrameworkCore;
    using SocialDB.Data;
    using SocialDB.Models;

    public class DataSeeder
    {
        private readonly SocialDbContext _context;

        public DataSeeder(SocialDbContext context)
        {
            _context = context;
        }

        public async Task SeedDataAsync()
        {
            try
            {
                Console.WriteLine("Генерируем тестовые данные с помощью Bogus...");

                // Generate users
                var userFaker = new Bogus.Faker<User>()
                    .RuleFor(u => u.Name, f => f.Name.FullName())
                    .RuleFor(u => u.Gender, f => f.Random.Int(0, 1))
                    .RuleFor(u => u.DateOfBirth, f => f.Date.Past(30, DateTime.Now.AddYears(-18)))
                    .RuleFor(u => u.LastVisit, f => f.Date.Recent(7))
                    .RuleFor(u => u.Online, f => f.Random.Bool(0.3f));

                var users = userFaker.Generate(20);
                await _context.Users.AddRangeAsync(users);
                await _context.SaveChangesAsync();

                // Generate friends
                var friendFaker = new Bogus.Faker<Friend>()
                    .RuleFor(f => f.FromUserId, f => f.PickRandom(users).UserId)
                    .RuleFor(f => f.ToUserId, f => f.PickRandom(users).UserId)
                    .RuleFor(f => f.Status, f => f.Random.Int(0, 2))
                    .RuleFor(f => f.SendDate, f => f.Date.Recent(30));

                // Ensure users don't friend themselves and avoid duplicates
                var friends = friendFaker.Generate(50)
                    .Where(f => f.FromUserId != f.ToUserId)
                    .GroupBy(f => new { f.FromUserId, f.ToUserId })
                    .Select(g => g.First())
                    .ToList();

                await _context.Friends.AddRangeAsync(friends);
                await _context.SaveChangesAsync();

                // Generate messages
                var messageFaker = new Bogus.Faker<Message>()
                    .RuleFor(m => m.AuthorId, f => f.PickRandom(users).UserId)
                    .RuleFor(m => m.SendDate, f => f.Date.Recent(15))
                    .RuleFor(m => m.Text, f => f.Lorem.Sentence())
                    .RuleFor(m => m.Likes, f => f.Make(f.Random.Int(0, 5), () => f.PickRandom(users).UserId).ToList());

                var messages = messageFaker.Generate(100);
                await _context.Messages.AddRangeAsync(messages);
                await _context.SaveChangesAsync();

                Console.WriteLine("Тестовые данные успешно сгенерированы!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при генерации тестовых данных: {ex.Message}");
            }
        }
    }
}