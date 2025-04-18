using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Category.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name).NotNull().NotEmpty();
            RuleFor(x => x.Description).NotNull().NotEmpty();
            RuleFor(x => x.Image)
            .NotNull().WithMessage("Main Image is required.")
            .Must(BeAValidImage).WithMessage("Main Image must be in image format (JPG, JPEG, PNG, GIF, BMP).");
        }
        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
