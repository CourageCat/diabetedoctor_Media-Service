using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq;
using System.Xml;

namespace MediaService.Application.UseCase.V1.Commands.FavouriteCategory;
public sealed class UpdateFavouriteCategoryCommandHandler : ICommandHandler<UpdateFavouriteCategoryCommand>
{
    private readonly IFavouriteCategoryRepository _favouriteCategoryRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateFavouriteCategoryCommandHandler(IFavouriteCategoryRepository favouriteCategoryRepository, ICategoryRepository categoryRepository, IUnitOfWork unitOfWork)
    {
        _favouriteCategoryRepository = favouriteCategoryRepository;
        _categoryRepository = categoryRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateFavouriteCategoryCommand request, CancellationToken cancellationToken)
    {
        // Find the correct list Categories (Remove the case Request contains incorrect CategoryId)
        var existedCategories = await _categoryRepository.FindListAsync(x => request.CategoryIds.Contains(x.Id.ToString()), cancellationToken);
        var ids = existedCategories.Select(x => x.Id).ToList();
        // Check if there are existed Category to Update then update, if not then do nothing
        if (!existedCategories.Any())
        {
            return Result.Success(new Success(FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Message));
        }
        // Find the duplicated Id between CategoryId in Request and CategoryId in Favourite Category
        var duplicatedCategory = await _favouriteCategoryRepository.FindListAsync(x => ids.Contains(x.CategoryId) && x.UserId == UserId.Of(request.UserId), cancellationToken);
        var duplicatedIds = duplicatedCategory.Select(x => x.CategoryId).ToList();
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await RemoveOldFavouriteCategoriesOfUserAsync(duplicatedIds, request.UserId, cancellationToken);
            await AddNewFavouriteCategoriesOfUserAsync(duplicatedIds, ids, request.UserId, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();

        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
        return Result.Success(new Success(FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.UpdateFavouriteCategorySuccessfully.GetMessage().Message));
    }

    private async Task RemoveOldFavouriteCategoriesOfUserAsync(List<ObjectId> duplicatedIds, string userId, CancellationToken cancellationToken)
    {
        var categoriesInFavourite = await _favouriteCategoryRepository.FindListAsync(x => x.UserId == UserId.Of(userId), cancellationToken);
        var categoriesInFavouriteIds = categoriesInFavourite.Select(x => x.CategoryId).ToList();
        var categoryIdsToRemove = categoriesInFavouriteIds.Where(x => !duplicatedIds.Contains(x)).ToList();
        if (categoryIdsToRemove.Count == 0)
        {
            return;
        }
        var categoriesToRemove = await _favouriteCategoryRepository.FindListAsync(x => categoryIdsToRemove.Contains(x.CategoryId) && x.UserId == UserId.Of(userId));
        var idsToRemove = categoriesToRemove.Select(x => x.Id).ToList();
        await _favouriteCategoryRepository.DeleteManyAsync(_unitOfWork.ClientSession, idsToRemove, cancellationToken);
    }
    private async Task AddNewFavouriteCategoriesOfUserAsync(List<ObjectId> duplicatedIds, List<ObjectId> categoryInRequestIds, string userId, CancellationToken cancellationToken)
    {
        var idsToUpdate = categoryInRequestIds.Where(x => !duplicatedIds.Contains(x)).ToList();
        if (idsToUpdate.Count == 0)
        {
            return;
        }
        var favouriteCategoriesAdded = new List<Domain.Models.FavouriteCategory>();
        idsToUpdate.ForEach(categoryId =>
        {
            var favouriteCategoryAddedId = ObjectId.GenerateNewId();
            favouriteCategoriesAdded.Add(Domain.Models.FavouriteCategory.Create(favouriteCategoryAddedId, categoryId, UserId.Of(userId)));
        });
        await _favouriteCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, favouriteCategoriesAdded, cancellationToken);
    }
}
