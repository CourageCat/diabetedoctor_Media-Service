using FluentValidation;
using MediaService.Contract.Services.User;
using MongoDB.Driver;

namespace MediaService.Contract.Services.User.Validators
{
    public class CreateUserValidator : AbstractValidator<CreateUserCommand>
    {       
        public CreateUserValidator()
        {
            RuleFor(x => x.Id).NotNull().NotEmpty();
            RuleFor(x => x.FullName).NotNull().NotEmpty();
            RuleFor(x => x.PublicUrl).NotNull().NotEmpty();
        }      
    }
}
