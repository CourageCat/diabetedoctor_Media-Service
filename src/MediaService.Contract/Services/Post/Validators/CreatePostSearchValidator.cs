using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Post.Validators
{
    public class CreatePostSearchValidator : AbstractValidator<CreatePostSearchCommand>
    {

        public CreatePostSearchValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được để trống!");
            RuleFor(x => x.Title).NotEmpty().WithMessage("Tiêu đề không được để trống!");
            RuleFor(x => x.CreatedDate).NotEmpty().WithMessage("Ngày tạo không được để trống!");
            RuleFor(x => x.CategoryId).NotEmpty().WithMessage("Id của thể loại không được để trống!");
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
        }
    }
}
