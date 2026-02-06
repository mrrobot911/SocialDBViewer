namespace SocialDBViewer.Presentation;

using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Events;

public static class LoggingExtensions
{
    public static IHostBuilder ConfigureSerilog(this IHostBuilder builder)
    {
        return builder.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
                .Enrich.WithMachineName()
                .Enrich.WithThreadId()
                .Enrich.WithProperty("Application", "SocialDBViewer")
                .Enrich.WithProperty("Environment", context.HostingEnvironment.EnvironmentName);
        });
    }

    public static void CreateBootstrapLogger()
    {
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "{Timestamp:HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateBootstrapLogger();
    }
}
