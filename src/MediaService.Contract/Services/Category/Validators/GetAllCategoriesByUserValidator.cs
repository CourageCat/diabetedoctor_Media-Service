using FluentValidation;

namespace MediaService.Contract.Services.Category.Validators;
public class GetAllCategoriesByUserValidator : AbstractValidator<GetAllCategoriesByUserQuery>
{
    public GetAllCategoriesByUserValidator()
    {
        RuleFor(x => x.UserId).NotNull().NotEmpty();
    }
}
