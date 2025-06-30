using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Post.Validators
{
    public class CreatePostValidator : AbstractValidator<CreatePostCommand>
    {
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp" };

        public CreatePostValidator()
        {
            RuleFor(x => x.Title).NotEmpty().WithMessage("Tiêu đề không được để trống!");
            RuleFor(x => x.Content).NotEmpty().WithMessage("Mô tả không được để trống!");
            RuleFor(x => x.ContentHtml).NotEmpty().WithMessage("Mô tả dạng html không được để trống!");
            RuleFor(x => x.Thumbnail)
            .NotNull().WithMessage("Hình ảnh không được để trống!")
            .Must(BeAValidImage).WithMessage("Hình ảnh phải tuân theo các format (JPG, JPEG, PNG, GIF, BMP)!");
            RuleFor(x => x.CategoryIds).NotEmpty().WithMessage("Các thể loại của người dùng không được để trống!");
            RuleFor(x => x.Images).NotEmpty().WithMessage("Id của các hình ảnh không được để trống!");
            RuleFor(x => x.DoctorId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
            RuleFor(x => x.IsDraft).NotEmpty().WithMessage("Hãy xác định đây là bản nháp hay chính thức!");
        }
        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;
            var extension = Path.GetExtension(file.FileName).ToLower();
            return _allowedImageExtensions.Contains(extension);
        }
    }
}
