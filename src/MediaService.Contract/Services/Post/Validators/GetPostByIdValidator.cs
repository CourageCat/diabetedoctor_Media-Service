using FluentValidation;

namespace MediaService.Contract.Services.Post.Validators;
public class GetPostByIdValidator : AbstractValidator<GetPostByIdQuery>
{
    public GetPostByIdValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id của bài viết không được để trống!"); ;
    }
}
