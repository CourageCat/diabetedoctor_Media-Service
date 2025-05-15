using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.BookMark.Validators
{
    public class UpdateBookMarkValidator : AbstractValidator<UpdateBookMarkCommand>
    {      
        public UpdateBookMarkValidator()
        {
            RuleFor(x => x.PostId).NotEmpty().WithMessage("Id của bài viết không được để trống!");
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
        }
    }
}
