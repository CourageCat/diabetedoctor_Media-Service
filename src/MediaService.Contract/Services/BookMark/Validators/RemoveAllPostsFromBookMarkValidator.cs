using FluentValidation;

namespace MediaService.Contract.Services.BookMark.Validators;
public class RemoveAllPostsFromBookMarkValidator : AbstractValidator<RemoveAllPostsFromBookMarkCommand>
{
    public RemoveAllPostsFromBookMarkValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty();
    }
}
