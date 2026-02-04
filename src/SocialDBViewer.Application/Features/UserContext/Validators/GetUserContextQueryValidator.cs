namespace SocialDBViewer.Application.Features.UserContext.Validators;

using FluentValidation;
using SocialDBViewer.Application.Features.UserContext.Queries;

public class GetUserContextQueryValidator : AbstractValidator<GetUserContextQuery>
{
    public GetUserContextQueryValidator()
    {
        RuleFor(x => x.UserName)
            .NotEmpty().WithMessage("Имя пользователя не может быть пустым")
            .MaximumLength(100).WithMessage("Имя пользователя не может превышать 100 символов");
    }
}
