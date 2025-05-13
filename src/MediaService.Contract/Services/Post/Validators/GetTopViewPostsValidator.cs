using FluentValidation;

namespace MediaService.Contract.Services.Post.Validators;
public class GetTopViewPostsValidator : AbstractValidator<GetTopViewPostsQuery>
{
    public GetTopViewPostsValidator()
    {
        RuleFor(x => x.NumberOfPosts).NotNull().NotEmpty().GreaterThan(0).WithMessage("Number of Posts must higher than 0!");
        RuleFor(x => x.NumberOfDays).NotNull().NotEmpty().GreaterThan(0).WithMessage("Number of Days must higher than 0!");
    }
}
