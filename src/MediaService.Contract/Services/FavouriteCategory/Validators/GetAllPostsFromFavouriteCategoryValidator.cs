using FluentValidation;

namespace MediaService.Contract.Services.FavouriteCategory.Validators;
public class GetAllPostsFromFavouriteCategoryValidator : AbstractValidator<GetAllPostsFromFavouriteCategoryQuery>
{
    public GetAllPostsFromFavouriteCategoryValidator()
    {
        RuleFor(x => x.UserId).NotEmpty().WithMessage("Id của người dùng không được để trống!");
    }
}
