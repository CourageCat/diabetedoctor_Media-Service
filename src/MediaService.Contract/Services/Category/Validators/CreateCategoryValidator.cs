using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Category.Validators
{
    public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public CreateCategoryValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Tên của thể loại không được để trống!");
            RuleFor(x => x.Description).NotEmpty().WithMessage("Mô tả của thể loại không được để trống!");
            RuleFor(x => x.Image)
            .NotNull().WithMessage("Thiếu hình ảnh!")
            .Must(BeAValidImage).WithMessage("Hình ảnh phải tuân theo các format (JPG, JPEG, PNG, GIF, BMP)!");
        }
        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = System.IO.Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
