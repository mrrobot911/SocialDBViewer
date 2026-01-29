namespace SocialDBViewer.Application.DependencyInjection;

using Microsoft.Extensions.DependencyInjection;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Application.Services;

public static class ApplicationServiceConfiguration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<ISocialService, SocialService>();
        return services;
    }
}
