using FluentValidation;

namespace MediaService.Contract.Services.Post.Validators;
public class GetPostByIdValidator : AbstractValidator<GetPostByIdQuery>
{
    public GetPostByIdValidator()
    {
        RuleFor(x => x.Id).NotNull().NotEmpty();
    }
}
