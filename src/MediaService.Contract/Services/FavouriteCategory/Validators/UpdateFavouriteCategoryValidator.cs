using FluentValidation;
namespace MediaService.Contract.Services.FavouriteCategory.Validators;

public class UpdateFavouriteCategoryValidator : AbstractValidator<UpdateFavouriteCategoryCommand>
{      
    public UpdateFavouriteCategoryValidator()
    {
        RuleFor(x => x.CategoryIds)
        .NotNull()
        .Must(ids => ids != null
                 && ids.Count >= 3
                 && ids.Count <= 5
                 && ids.Distinct().Count() == ids.Count)
        .WithMessage("CategoryIds must contain between 3 and 5 unique items.");

        RuleFor(x => x.UserId).NotNull().NotEmpty();
    }       
}
