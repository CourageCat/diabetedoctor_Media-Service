using FluentValidation;

namespace MediaService.Contract.Services.Category.Validators;

public class DeleteCategoryValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("Id của thể loại không được để trống!");
    }
}
