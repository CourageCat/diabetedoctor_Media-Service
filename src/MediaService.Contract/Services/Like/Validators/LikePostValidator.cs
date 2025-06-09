using FluentValidation;
using MediaService.Contract.Services.Post;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Like.Validators
{
    public class LikePostValidator : AbstractValidator<LikePostCommand>
    {      
        public LikePostValidator()
        {
            RuleFor(x => x.PostId).NotEmpty().WithMessage("Id của bài viết không được để trống!");
            RuleFor(x => x.UserId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
        }
    }
}
