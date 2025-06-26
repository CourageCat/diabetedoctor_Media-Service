using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Media.Validators
{
    public class DeleteImageValidator : AbstractValidator<DeleteImageCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public DeleteImageValidator()
        {
            RuleFor(x => x.ImageId)
                .NotEmpty().WithMessage("Id của hình ảnh không được phép để trống!");
        }
    }
}
