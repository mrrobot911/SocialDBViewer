namespace SocialDBViewer.Tests.Domain;

using SocialDBViewer.Domain.Common;
using SocialDBViewer.Domain.ValueObjects;
using Xunit;

public class FullNameTests
{
    [Theory]
    [InlineData("John Doe")]
    public void Create_ValidFullName_ReturnsSuccess(string input)
    {
        // Act
        var result = FullName.Create(input);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(input.Trim(), result.Value.Full);
    }

    [Theory]
    [InlineData("Jean-Philippe de la Fontaine")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Test@Name")]
    public void Create_InvalidFormat_ReturnsFailure(string input)
    {
        // Act
        var result = FullName.Create(input);

        // Assert
        Assert.True(result.IsFailure);
    }

    [Fact]
    public void Create_NamePartTooLong_ReturnsFailure()
    {
        // Arrange
        var longPart = new string('A', 51);
        var name = $"{longPart} Smith";

        // Act
        var result = FullName.Create(name);

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains("50", result.Error.Description);
    }

    [Fact]
    public void Create_EachPart50Chars_ReturnsSuccess()
    {
        // Arrange
        var part1 = new string('A', 50);
        var part2 = new string('B', 50);
        var name = $"{part1} {part2}";

        // Act
        var result = FullName.Create(name);

        // Assert
        Assert.True(result.IsSuccess, $"50+50 chars should be valid. Error: {result.Error?.Description}");
    }

    [Theory]
    [InlineData("John", "Doe", "John Doe")]
    [InlineData("Anna-Maria", "O'Connor", "Anna-Maria O'Connor")]
    [InlineData("Li", "Wei", "Li Wei")]
    public void Create_TwoParts_ReturnsCorrectFullName(string firstName, string lastName, string expected)
    {
        // Act
        var result = FullName.Create(firstName, lastName);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(expected, result.Value.Full);
        Assert.Equal(firstName, result.Value.FirstName);
        Assert.Equal(lastName, result.Value.LastName);
    }

    [Fact]
    public void Create_FirstNameEmpty_ReturnsFailure()
    {
        // Act
        var result = FullName.Create(string.Empty, "Doe");

        // Assert
        Assert.True(result.IsFailure);
        Assert.Contains("cannot be empty", result.Error.Description);
    }

    [Fact]
    public void UnsafeCreate_ValidString_ReturnsFullName()
    {
        // Act
        var fullName = FullName.UnsafeCreate("John Doe");

        // Assert
        Assert.Equal("John", fullName.FirstName);
        Assert.Equal("Doe", fullName.LastName);
        Assert.Equal("John Doe", fullName.Full);
    }

    [Fact]
    public void UnsafeCreate_EmptyString_ReturnsUnknown()
    {
        // Act
        var fullName = FullName.UnsafeCreate(string.Empty);

        // Assert
        Assert.Equal("Unknown", fullName.FirstName);
        Assert.Equal(string.Empty, fullName.LastName);
        Assert.Equal("Unknown", fullName.Full);
    }

    [Fact]
    public void UnsafeCreate_SingleWord_ReturnsItAsFirstName()
    {
        // Act
        var fullName = FullName.UnsafeCreate("John");

        // Assert
        Assert.Equal("John", fullName.FirstName);
        Assert.Equal(string.Empty, fullName.LastName);
        Assert.Equal("John", fullName.Full);
    }
}
