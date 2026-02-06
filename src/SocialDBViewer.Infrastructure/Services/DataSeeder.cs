namespace SocialDBViewer.Infrastructure.Services;

using Bogus;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Enums;
using SocialDBViewer.Domain.ValueObjects;
using SocialDBViewer.Infrastructure.Data;

public class DataSeeder
{
    private readonly SocialDbContext _context;
    private readonly ILogger<DataSeeder> _logger;

    public DataSeeder(SocialDbContext context, ILogger<DataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedDataAsync(CancellationToken ct = default)
    {
        try
        {
            _logger.LogInformation("Generating test data...");

            await using var transaction = await _context.Database.BeginTransactionAsync(ct);

            var userFaker = new Faker<User>()
                .CustomInstantiator(f =>
                {
                    var firstName = f.Name.FirstName();
                    var lastName = f.Name.LastName();
                    var nameResult = FullName.UnsafeCreate($"{firstName} {lastName}");

                    return User.Create(
                    nameResult.Full,
                    f.PickRandom<Gender>(),
                    f.Date.Past(30, DateTime.UtcNow.AddYears(-18)).ToUniversalTime()).Value;
                })
                .RuleFor(u => u.LastVisit, f => f.Date.Recent(7).ToUniversalTime())
                .RuleFor(u => u.Online, f => f.Random.Bool(0.3f));

            var users = userFaker.Generate(20);
            await _context.Users.AddRangeAsync(users, ct);
            await _context.SaveChangesAsync(ct);

            var friendFaker = new Faker<Friend>()
                .RuleFor(f => f.FromUserId, f => f.PickRandom(users).UserId)
                .RuleFor(f => f.ToUserId, (f, ctx) =>
                    f.PickRandom(users.Where(u => u.UserId != ctx.FromUserId)).UserId)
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
                .RuleFor(m => m.Likes, f => f.Make(
                    f.Random.Int(0, 6),
                    () => f.PickRandom(users).UserId).ToList());

            var messages = messageFaker.Generate(120);

            await _context.Friends.AddRangeAsync(friends, ct);
            await _context.Messages.AddRangeAsync(messages, ct);

            await _context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            _logger.LogInformation("Test data generated successfully. Users: {UserCount}, Friends: {FriendCount}, Messages: {MessageCount}", users.Count, friends.Count, messages.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error seeding database: {ErrorMessage}", ex.Message);
            throw;
        }
    }
}
