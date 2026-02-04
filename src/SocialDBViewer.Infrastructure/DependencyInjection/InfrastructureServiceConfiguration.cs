namespace SocialDBViewer.Infrastructure.DependencyInjection;

using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Infrastructure.Data;
using SocialDBViewer.Infrastructure.Repositories;
using SocialDBViewer.Infrastructure.Services;

public static class InfrastructureServiceConfiguration
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SocialDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IFriendRepository, FriendRepository>();
        services.AddScoped<IMessageRepository, MessageRepository>();

        services.AddScoped<DataSeeder>();
        services.AddScoped<DatabaseInitializer>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}
