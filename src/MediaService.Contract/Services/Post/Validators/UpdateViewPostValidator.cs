using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.Post.Validators
{
    public class UpdateViewPostValidator : AbstractValidator<UpdateViewPostCommand>
    {

        public UpdateViewPostValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id không được để trống!");
        }
    }
}
