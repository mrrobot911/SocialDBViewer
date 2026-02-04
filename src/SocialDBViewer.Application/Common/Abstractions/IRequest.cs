namespace SocialDBViewer.Application.Common.Abstractions;

public interface IRequest<TResponse>
{
}

public interface ICommand : IRequest<Unit>
{
}

public interface IQuery<TResponse> : IRequest<TResponse>
{
}

public sealed record Unit;
