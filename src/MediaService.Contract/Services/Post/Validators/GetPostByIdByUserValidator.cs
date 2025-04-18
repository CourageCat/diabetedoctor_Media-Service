using FluentValidation;

namespace MediaService.Contract.Services.Post.Validators;
public class GetPostByIdByUserValidator : AbstractValidator<GetPostByIdByUserQuery>
{
    public GetPostByIdByUserValidator()
    {
        RuleFor(x => x.Id).NotNull().NotEmpty();
    }
}
