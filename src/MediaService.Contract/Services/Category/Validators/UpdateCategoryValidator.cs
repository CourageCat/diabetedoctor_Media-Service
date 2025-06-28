using FluentValidation;

namespace MediaService.Contract.Services.Category.Validators;

public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
{
    private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

    public UpdateCategoryValidator()
    {
        // Only validate format if Image is not null
        RuleFor(x => x.Image)
            .Must(BeAValidImage)
            .WithMessage("Hình ảnh phải tuân theo các format (JPG, JPEG, PNG, GIF, BMP)!")
            .When(x => x.Image != null);
    }

    private bool BeAValidImage(IFormFile? file)
    {
        if (file == null)
        {
            return true;
        }
        var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
        return _allowedImageExtensions.Contains(extension);
    }
}
