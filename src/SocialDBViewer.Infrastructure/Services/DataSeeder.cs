namespace SocialDBViewer.Infrastructure.Services;

using Bogus;
using Microsoft.EntityFrameworkCore;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Enums;
using SocialDBViewer.Domain.ValueObjects;
using SocialDBViewer.Infrastructure.Data;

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
            Console.WriteLine("Генерируем тестовые данные...");

            await using var transaction = await _context.Database.BeginTransactionAsync();

            var userFaker = new Faker<User>()
                    .CustomInstantiator(f => new User(
                        new FullName(f.Name.FirstName(), f.Name.LastName()),
                        f.PickRandom<Gender>(),
                        f.Date.Past(30, DateTime.UtcNow.AddYears(-18)).ToUniversalTime()))
                .RuleFor(u => u.LastVisit, f => f.Date.Recent(7).ToUniversalTime())
                .RuleFor(u => u.Online, f => f.Random.Bool(0.3f));

            var users = userFaker.Generate(20);
            await _context.Users.AddRangeAsync(users);
            await _context.SaveChangesAsync();

            var friendFaker = new Faker<Friend>()
                .RuleFor(f => f.FromUserId, f => f.PickRandom(users).UserId)
                .RuleFor(f => f.ToUserId, (f, ctx) => f.PickRandom(users.Where(u => u.UserId != ctx.FromUserId)).UserId)
                .RuleFor(f => f.Status, f => f.PickRandom<FriendshipStatus>())
                .RuleFor(f => f.SendDate, f => f.Date.Recent(30).ToUniversalTime());

            var friends = friendFaker.Generate(80)
                .GroupBy(f => new { f.FromUserId, f.ToUserId })
                .Select(g => g.First())
                .ToList();

            var messageFaker = new Faker<Message>()
                .RuleFor(m => m.AuthorId, f => f.PickRandom(users).UserId)
                .RuleFor(m => m.SendDate, f => f.Date.Recent(15).ToUniversalTime())
                .RuleFor(m => m.Text, f => f.Lorem.Sentence(15, 30))
                .RuleFor(m => m.Likes, f => f.Make(f.Random.Int(0, 6), () => f.PickRandom(users).UserId).ToList());

            var messages = messageFaker.Generate(120);

            await _context.Friends.AddRangeAsync(friends);
            await _context.Messages.AddRangeAsync(messages);

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            Console.WriteLine("Тестовые данные сгенерированы.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка наполнения базы данных: {ex.Message}");
            throw;
        }
    }
}
