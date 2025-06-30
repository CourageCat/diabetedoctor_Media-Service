using FluentValidation;

namespace MediaService.Contract.Services.Post.Validators;
public class ReviewPostValidator : AbstractValidator<ReviewPostCommand>
{
    public ReviewPostValidator()
    {
        RuleFor(x => x.IsApproved).NotEmpty().WithMessage("Hãy xác định đồng ý hay từ chối bài viết này!"); ;
    }
}
