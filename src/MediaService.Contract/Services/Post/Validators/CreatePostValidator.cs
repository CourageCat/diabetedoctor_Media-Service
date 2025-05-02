using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Post.Validators
{
    public class CreatePostValidator : AbstractValidator<CreatePostCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public CreatePostValidator()
        {
            RuleFor(x => x.Title).NotNull().NotEmpty();
            RuleFor(x => x.Content).NotNull().NotEmpty();
            RuleFor(x => x.ContentHtml).NotNull().NotEmpty();
            RuleFor(x => x.Image)
            .NotNull().WithMessage("Main Image is required.")
            .Must(BeAValidImage).WithMessage("Main Image must be in image format (JPG, JPEG, PNG, GIF, BMP).");
            RuleFor(x => x.CategoryId).NotNull().NotEmpty();
            RuleFor(x => x.UserId).NotNull().NotEmpty();
        }
        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
