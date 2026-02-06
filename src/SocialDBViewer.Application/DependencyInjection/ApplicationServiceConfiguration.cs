namespace SocialDBViewer.Application.DependencyInjection;

using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SocialDBViewer.Application.Common;
using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Application.Features.UserContext.Queries;
using SocialDBViewer.Application.Features.UserContext.Validators;
using SocialDBViewer.Domain.Common;

public static class ApplicationServiceConfiguration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IApplicationMediator, ApplicationMediator>();

        services.AddScoped<IRequestHandler<GetUserContextQuery, Result<UserContextDto>>, GetUserContextQueryHandler>();

        services.AddValidatorsFromAssemblyContaining<GetUserContextQueryValidator>();

        return services;
    }
}
