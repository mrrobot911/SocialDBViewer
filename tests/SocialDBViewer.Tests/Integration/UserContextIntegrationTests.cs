namespace SocialDBViewer.Tests.Integration;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.DependencyInjection;
using SocialDBViewer.Application.Features.UserContext.Queries;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Infrastructure.Data;
using SocialDBViewer.Infrastructure.Repositories;
using SocialDBViewer.Infrastructure.Services;
using Xunit;

public class UserContextIntegrationTests : IAsyncLifetime
{
    private readonly ServiceProvider _sp;
    private readonly SocialDbContext _ctx;

    public UserContextIntegrationTests()
    {
        var services = new ServiceCollection();

        services.AddDbContext<SocialDbContext>(opt =>
            opt.UseInMemoryDatabase("IntegrationTestDb_" + Guid.NewGuid())
                .ConfigureWarnings(warnings =>
                    warnings.Ignore(InMemoryEventId.TransactionIgnoredWarning)));

        services.AddLogging(builder =>
        {
            builder.AddConsole();
            builder.SetMinimumLevel(LogLevel.Information);
        });

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFriendRepository, FriendRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        services.AddScoped<DataSeeder>();
        services.AddScoped<DatabaseInitializer>();

        services.AddApplicationServices();

        _sp = services.BuildServiceProvider();
        _ctx = _sp.GetRequiredService<SocialDbContext>();
    }

    public async Task InitializeAsync()
    {
        await _ctx.Database.EnsureDeletedAsync();
        await _ctx.Database.EnsureCreatedAsync();

        var seeder = _sp.GetRequiredService<DataSeeder>();
        await seeder.SeedDataAsync();
    }

    public Task DisposeAsync() => _ctx.DisposeAsync().AsTask();

    [Fact]
    public async Task ExistingUser_ReturnsContext()
    {
        // Arrange
        var mediator = _sp.GetRequiredService<IApplicationMediator>();

        var name = await _ctx.Users
            .Select(u => u.Name.Full)
            .FirstOrDefaultAsync();

        Assert.False(string.IsNullOrEmpty(name), "Seeding error");

        var query = new GetUserContextQuery { UserName = name };

        // Act
        var result = await mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess, result.Error?.Description ?? "No error message");
        Assert.NotNull(result.Value.User);
    }
}
