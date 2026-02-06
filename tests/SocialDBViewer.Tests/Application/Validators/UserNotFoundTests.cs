namespace SocialDBViewer.Tests.Application.GetUserContext;

using Microsoft.Extensions.Logging;
using Moq;
using SocialDBViewer.Application.Features.UserContext.Queries;
using SocialDBViewer.Application.Features.UserContext.Validators;
using SocialDBViewer.Application.Interfaces;
using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Exceptions;
using Xunit;

public class UserNotFoundTests
{
    private readonly Mock<IUserRepository> _userRepo = new();
    private readonly Mock<IFriendRepository> _friendRepo = new();
    private readonly Mock<IMessageRepository> _msgRepo = new();

    [Fact]
    public async Task NonExistentUser_ReturnsNotFound()
    {
        // Arrange
        _userRepo.Setup(r => r.GetUserByNameAsync("Ghost", It.IsAny<CancellationToken>()))
                 .ReturnsAsync(Result<User>.Failure(UserErrors.NotFound("Ghost")));

        var handler = CreateHandler();
        var query = new GetUserContextQuery { UserName = "Ghost" };

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.NotFound", result.Error.Code);
    }

    private GetUserContextQueryHandler CreateHandler() =>
        new(_userRepo.Object, _friendRepo.Object, _msgRepo.Object, new GetUserContextQueryValidator(), Mock.Of<ILogger<GetUserContextQueryHandler>>());
}
