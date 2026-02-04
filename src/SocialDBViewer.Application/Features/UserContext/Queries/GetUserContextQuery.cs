namespace SocialDBViewer.Application.Features.UserContext.Queries;

using SocialDBViewer.Application.Common.Abstractions;
using SocialDBViewer.Application.Features.UserContext.Dtos;

public class GetUserContextQuery : IQuery<UserContextDto?>
{
    public string UserName { get; init; } = string.Empty;
}
