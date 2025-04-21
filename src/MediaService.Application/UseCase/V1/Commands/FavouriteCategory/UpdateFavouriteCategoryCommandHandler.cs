using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Domain.Abstractions.Repositories;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Threading;

namespace MediaService.Application.UseCase.V1.Commands.FavouriteCategory;
public sealed class UpdateFavouriteCategoryCommandHandler : ICommandHandler<UpdateFavouriteCategoryCommand>
{
    private readonly IFavouriteCategoryRepository _favouriteCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICategoryRepository _categoryRepository;

    public UpdateFavouriteCategoryCommandHandler(IFavouriteCategoryRepository favouriteCategoryRepository, IUserRepository userRepository, ICategoryRepository categoryRepository)
    {
        _favouriteCategoryRepository = favouriteCategoryRepository;
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<Result> Handle(UpdateFavouriteCategoryCommand request, CancellationToken cancellationToken)
    {
        // Check User existed
        var userFound = await _userRepository.FindSingleAsync(x => x.Id == request.UserId) ?? throw new UserException.UserNotFoundException();
        // Find the list of Categories in request that match the list of Categories in Category Collection
        var existedCategories = await _categoryRepository.FindListAsync(x => request.CategoryIds.Contains(x.Id.ToString()), cancellationToken);
        // Check if there are existed Category to Update then update, if not then do nothing
        if (existedCategories.Any())
        {
            // Remove the old favourite categories of User
            await RemoveOldFavouriteCategoriesOfUserAsync(userFound.Id, cancellationToken);
            // Convert Categories to List Ids
            var existedCategoryIds = existedCategories.Select(x => x.Id.ToString()).ToList();
            // Add the new favourite categories of User
            await AddNewFavouriteCategoriesOfUserAsync(userFound.Id.ToString(), existedCategoryIds, cancellationToken);
        }
        return Result.Success(new Success(FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Message));
    }

    public async Task RemoveOldFavouriteCategoriesOfUserAsync(string userId, CancellationToken cancellationToken)
    {
        // Find all categories from favourite category of user
        var categoriesFromFavourite = await _favouriteCategoryRepository.FindListAsync(x => x.UserId == userId, cancellationToken);
        // Get all Ids from categories
        var ids = categoriesFromFavourite.Select(x => x.Id).ToList();
        // Remove all categories from favourite categories of user
        await _favouriteCategoryRepository.DeleteManyAsync(ids, cancellationToken);
    }
    public async Task AddNewFavouriteCategoriesOfUserAsync(string userId, List<string> categoryIds, CancellationToken cancellationToken)
    {
        var favouriteCategoriesAdded = new List<Domain.Models.FavouriteCategory>();
        categoryIds.ForEach(categoryId =>
        {
            favouriteCategoriesAdded.Add(Domain.Models.FavouriteCategory.Create(ObjectId.Parse(categoryId), userId));
        });
        await _favouriteCategoryRepository.CreateManyAsync(favouriteCategoriesAdded, cancellationToken);
    }
}
