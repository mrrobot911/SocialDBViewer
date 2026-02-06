namespace SocialDBViewer.Tests.Application.Validators;

using FluentValidation.TestHelper;
using SocialDBViewer.Application.Features.UserContext.Queries;
using SocialDBViewer.Application.Features.UserContext.Validators;
using Xunit;

public class GetUserContextQueryValidatorTests
{
    private readonly GetUserContextQueryValidator _validator = new();

    [Fact]
    public void EmptyName_HasError()
    {
        // Arrange
        var q = new GetUserContextQuery { UserName = string.Empty };

        // Act
        var r = _validator.TestValidate(q);

        // Assert
        r.ShouldHaveValidationErrorFor(x => x.UserName);
    }

    [Fact]
    public void TooLongName_HasError()
    {
        // Arrange
        var q = new GetUserContextQuery { UserName = new string('A', 101) };

        // Act
        var r = _validator.TestValidate(q);

        // Assert
        r.ShouldHaveValidationErrorFor(x => x.UserName);
    }

    [Fact]
    public void ValidName_Passes()
    {
        // Arrange
        var q = new GetUserContextQuery { UserName = "Anna Smith" };

        // Act
        var r = _validator.TestValidate(q);

        // Assert
        r.ShouldNotHaveAnyValidationErrors();
    }
}
