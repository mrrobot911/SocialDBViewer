namespace SocialDB
{
    using System;
    using System.Threading.Tasks;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.DependencyInjection;
    using SocialDB.Services;
    using SocialDB.Services.Interfaces;
    using SocialDB.Views;

    internal class Program
    {
        private static async Task Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("Имя пользователя не задано!");
                return;
            }

            var userName = args[0];

            if (string.IsNullOrEmpty(userName))
            {
                Console.WriteLine("Имя пользователя не может быть пустым!");
                return;
            }

            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", optional: false)

                // .AddEnvironmentVariables() // This method doesn't exist in this version
                .Build();

            var services = new ServiceCollection();
            services.AddSingleton<IConfiguration>(configuration);
            ServiceConfiguration.ConfigureServices(services, configuration);

            var serviceProvider = services.BuildServiceProvider();

            // Initialize database
            using var scope = serviceProvider.CreateScope();
            var databaseInitializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
            await databaseInitializer.InitializeAsync();

            var socialService = scope.ServiceProvider.GetRequiredService<ISocialService>();
            var userView = scope.ServiceProvider.GetRequiredService<UserView>();

            try
            {
                var userContext = await socialService.GetUserContextAsync(userName);

                if (userContext.User == null || userContext.User.UserId == 0)
                {
                    Console.WriteLine($"Пользователь '{userName}' не найден!");
                    return;
                }

                userView.Display(userContext);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
