namespace SocialDBViewer.Application.Common;

using Microsoft.Extensions.DependencyInjection;
using SocialDBViewer.Application.Common.Abstractions;

public class ApplicationMediator : IApplicationMediator
{
    private readonly IServiceProvider _serviceProvider;

    public ApplicationMediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default)
    {
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));
        var handler = _serviceProvider.GetRequiredService(handlerType);

        var handleMethod = handlerType.GetMethod("Handle")!;
        var task = (Task<TResponse>)handleMethod.Invoke(handler, new object[] { request, ct })!;

        return await task;
    }

    public async Task Send(ICommand command, CancellationToken ct = default)
    {
        await Send<Unit>(command, ct);
    }
}
