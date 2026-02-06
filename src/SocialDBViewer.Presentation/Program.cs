namespace SocialDBViewer.Presentation;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Serilog;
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
        try
        {
            Log.Information("SocialDBViewer started");
            var host = Host.CreateDefaultBuilder(args)
                            .ConfigureSerilog()
                            .ConfigureServices((context, services) =>
                            {
                                services.AddInfrastructure(context.Configuration);
                                services.AddApplicationServices();
                                services.AddSingleton<UserView>();
                            })
                            .Build();

            Log.Information(
                "Host built. Environment: {Env}",
                host.Services.GetRequiredService<IHostEnvironment>().EnvironmentName);

            if (args.Length == 0 || args.All(string.IsNullOrWhiteSpace))
            {
                Log.Warning("Application started without username argument");
                return;
            }

            var username = string.Join(" ", args).Trim();
            Log.Information("Processing request for user: {Username}", username);

            using var scope = host.Services.CreateScope();

            var initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
            await initializer.InitializeAsync();

            var mediator = scope.ServiceProvider.GetRequiredService<IApplicationMediator>();
            var view = scope.ServiceProvider.GetRequiredService<UserView>();

            var query = new GetUserContextQuery { UserName = username };
            var context = await mediator.Send(query);

            if (context.IsFailure)
            {
                Console.WriteLine($"Пользователь '{username}' не найден.");
                return;
            }

            view.Display(context.Value);
            Log.Information("Request completed successfully for {Username}", username);
        }
        catch (Exception ex)
        {
            Log.Fatal(ex, "Application terminated unexpectedly");
        }
        finally
        {
            Log.CloseAndFlush();
        }
    }
}
