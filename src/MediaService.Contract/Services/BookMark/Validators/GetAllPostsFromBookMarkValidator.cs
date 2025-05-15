using FluentValidation;

namespace MediaService.Contract.Services.BookMark.Validators;
public class GetAllPostsFromBookMarkValidator : AbstractValidator<GetAllPostsFromBookMarkQuery>
{
    public GetAllPostsFromBookMarkValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
    }
}
