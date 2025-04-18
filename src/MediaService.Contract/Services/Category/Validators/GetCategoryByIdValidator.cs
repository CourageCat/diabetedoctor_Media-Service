using FluentValidation;

namespace MediaService.Contract.Services.Category.Validators;

public class GetCategoryByIdValidator : AbstractValidator<GetCategoryByIdQuery>
{
    public GetCategoryByIdValidator()
    {
        RuleFor(x => x.Id).NotNull().NotEmpty();
    }
}
