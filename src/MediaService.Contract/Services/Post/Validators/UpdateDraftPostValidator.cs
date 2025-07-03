using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Post.Validators
{
    public class UpdateDraftPostValidator : AbstractValidator<UpdateDraftPostCommand>
    {

        public UpdateDraftPostValidator()
        {
            RuleFor(x => x.Content).NotEmpty().WithMessage("Mô tả không được để trống!");
            RuleFor(x => x.ContentHtml).NotEmpty().WithMessage("Mô tả dạng html không được để trống!");
            RuleFor(x => x.Images).NotEmpty().WithMessage("Id của các hình ảnh không được để trống!");
        }
    }
}
