namespace SocialDB.Services
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using SocialDB.Data;
    using SocialDB.Repositories;
    using SocialDB.Repositories.Interfaces;
    using SocialDB.Services;
    using SocialDB.Services.Interfaces;
    using SocialDB.Views;

    public static class ServiceConfiguration
    {
        public static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<SocialDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IFriendRepository, FriendRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();

            services.AddScoped<ISocialService, SocialService>();
            services.AddScoped<DataSeeder>();
            services.AddScoped<DatabaseInitializer>();

            services.AddSingleton<UserView>();
        }
    }
}