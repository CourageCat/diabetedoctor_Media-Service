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
                .NotEmpty().WithMessage("Hình ảnh không được để trống!");

            RuleForEach(x => x.Images)
                .Must(imageDto => BeAValidImage(imageDto.Image))
                .WithMessage("Hinh ảnh phải tuân theo các format (JPG, JPEG, PNG, GIF, BMP)!");
        }

        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
