namespace SocialDBViewer.Presentation;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.DependencyInjection;
using SocialDBViewer.Application.Features.UserContext.Queries;
using SocialDBViewer.Infrastructure.DependencyInjection;
using SocialDBViewer.Infrastructure.Services;
using SocialDBViewer.Presentation.Views;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        if (args.Length == 0 || args.All(string.IsNullOrWhiteSpace))
        {
            Console.WriteLine("Укажите имя пользователя: SocialDBViewer <username>");
            return;
        }

        var username = string.Join(" ", args).Trim();

        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var services = new ServiceCollection();

        services.AddInfrastructure(config);
        services.AddApplicationServices();

        services.AddSingleton<UserView>();

        var provider = services.BuildServiceProvider();

        using var scope = provider.CreateScope();

        var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
        await initializer.InitializeAsync();

        var mediator = scope.ServiceProvider.GetRequiredService<IApplicationMediator>();
        var view = scope.ServiceProvider.GetRequiredService<UserView>();

        try
        {
            var query = new GetUserContextQuery { UserName = username };
            var context = await mediator.Send(query);

            if (context is null)
            {
                Console.WriteLine($"Пользователь '{username}' не найден.");
                return;
            }

            view.Display(context);
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {ex.Message}");
            Console.ResetColor();
        }
    }
}
