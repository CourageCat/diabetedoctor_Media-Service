using FluentValidation;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace MediaService.Contract.Services.Media.Validators
{
    public class UploadImagesValidator : AbstractValidator<UploadImagesCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public UploadImagesValidator()
        {
            RuleFor(x => x.Images)
                .NotNull().WithMessage("Image list is required.")
                .NotEmpty().WithMessage("Please upload at least one image.");

            RuleForEach(x => x.Images)
                .Must(imageDto => BeAValidImage(imageDto.Image))
                .WithMessage("Each image must be in JPG, JPEG, PNG, GIF, or BMP format.");
        }

        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
