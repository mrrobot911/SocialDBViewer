namespace SocialDBViewer.Application.Features.UserContext.Queries;

using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.Features.UserContext.Dtos;
using SocialDBViewer.Domain.Common;

public sealed class GetUserContextQuery : IQuery<Result<UserContextDto>>
{
    public required string UserName { get; init; }
}
