namespace SocialDBViewer.Tests.Domain;

using SocialDBViewer.Domain.Common;
using Xunit;

public class ResultTests
{
    [Fact]
    public void Success_HasValue_NoError()
    {
        // Act
        var r = Result<string>.Success("ok");

        // Assert
        Assert.True(r.IsSuccess);
        Assert.False(r.IsFailure);
        Assert.Equal("ok", r.Value);
        Assert.Equal(Error.None, r.Error);
    }

    [Fact]
    public void Failure_HasError_NoValue()
    {
        // Arrange
        var err = Error.Validation("Test.Code", "Bad input");

        // Act
        var r = Result<string>.Failure(err);

        // Assert
        Assert.False(r.IsSuccess);
        Assert.True(r.IsFailure);
        Assert.Equal(err, r.Error);
        Assert.Throws<InvalidOperationException>(() => r.Value);
    }
}
