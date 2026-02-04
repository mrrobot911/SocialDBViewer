namespace SocialDBViewer.Application.Common.Abstractions;

public interface IApplicationMediator
{
    Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken ct = default);

    Task Send(ICommand command, CancellationToken ct = default);
}
