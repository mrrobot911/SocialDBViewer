namespace SocialDBViewer.Tests.Domain;

using SocialDBViewer.Domain.Entities;
using SocialDBViewer.Domain.Enums;
using Xunit;

public class UserCreationTests
{
    [Fact]
    public void Create_Valid_Succeeds()
    {
        // Act
        var result = User.Create("Ivan Petrov", Gender.Male, ValidBirth());

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal("Ivan Petrov", result.Value.Name.Full);
        Assert.False(result.Value.Online);
    }

    [Theory]
    [InlineData(-4)]
    [InlineData(-121)]
    public void Create_InvalidAge_Fails(int yearsOffset)
    {
        // Arrange
        var birth = DateTime.UtcNow.AddYears(yearsOffset);

        // Act
        var result = User.Create("Test", Gender.Male, birth);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("User.InvalidBirthDate", result.Error.Code);
    }

    private static DateTime ValidBirth(int age = 25) => DateTime.UtcNow.AddYears(-age);
}
