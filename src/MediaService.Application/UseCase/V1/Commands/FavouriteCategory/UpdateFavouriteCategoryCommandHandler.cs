using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Domain.Abstractions;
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
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFavouriteCategoryCommandHandler(IFavouriteCategoryRepository favouriteCategoryRepository, IUserRepository userRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _favouriteCategoryRepository = favouriteCategoryRepository;
        _userRepository = userRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateFavouriteCategoryCommand request, CancellationToken cancellationToken)
    {
        // Find the list of Categories in request that match the list of Categories in Category Collection
        var existedCategories = await _categoryRepository.FindListAsync(x => request.CategoryIds.Contains(x.Id.ToString()), cancellationToken);
        // Check if there are existed Category to Update then update, if not then do nothing
        if (existedCategories.Any())
        {
            // Remove the old favourite categories of User
            await RemoveOldFavouriteCategoriesOfUserAsync(request.UserId, cancellationToken);
            // Convert Categories to List Ids
            var existedCategoryIds = existedCategories.Select(x => x.Id.ToString()).ToList();
            // Add the new favourite categories of User
            await AddNewFavouriteCategoriesOfUserAsync(request.UserId, existedCategoryIds, cancellationToken);
        }
        return Result.Success(new Success(FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Message));
    }

    public async Task RemoveOldFavouriteCategoriesOfUserAsync(string userId, CancellationToken cancellationToken)
    {
        var categoriesFromFavourite = await _favouriteCategoryRepository.FindListAsync(x => x.UserId == userId, cancellationToken);
        var ids = categoriesFromFavourite.Select(x => x.Id).ToList();
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _favouriteCategoryRepository.DeleteManyAsync(_unitOfWork.ClientSession, ids, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
    public async Task AddNewFavouriteCategoriesOfUserAsync(string userId, List<string> categoryIds, CancellationToken cancellationToken)
    {
        var favouriteCategoriesAdded = new List<Domain.Models.FavouriteCategory>();
        categoryIds.ForEach(categoryId =>
        {
            var favouriteCategoryAddedId = ObjectId.GenerateNewId();
            favouriteCategoriesAdded.Add(Domain.Models.FavouriteCategory.Create(favouriteCategoryAddedId, ObjectId.Parse(categoryId), userId));
        });
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _favouriteCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, favouriteCategoriesAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
