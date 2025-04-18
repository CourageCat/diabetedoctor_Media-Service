using FluentValidation;
using MongoDB.Driver;

namespace MediaService.Contract.Services.BookMark.Validators
{
    public class UpdateBookMarkValidator : AbstractValidator<UpdateBookMarkCommand>
    {      
        public UpdateBookMarkValidator()
        {
            RuleFor(x => x.PostId).NotNull().NotEmpty();
            RuleFor(x => x.UserId).NotNull().NotEmpty();
        }       
    }
}
