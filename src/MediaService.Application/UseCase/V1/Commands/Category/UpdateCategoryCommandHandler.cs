using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;
using System.Drawing;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class UpdateCategoryCommandHandler : ICommandHandler<UpdateCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMediaService _mediaService;

    public UpdateCategoryCommandHandler(ICategoryRepository categoryRepository, IMediaService mediaService)
    {
        _categoryRepository = categoryRepository;
        _mediaService = mediaService;
    }

    public async Task<Result> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        // Check Category existed
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id.ToString() == request.Id) ?? throw new CategoryException.CategoryNotFoundException();
        var imageUpdated = categoryFound.Image;
        // Check if request has image, then remove the old image in Media Service first, then upload the new image and assign new value to imageUpdated
        if(request.Image != null)
        {
            // Remove the old image in Media Service
            await _mediaService.DeleteFileAsync(categoryFound.Image.PublicId);
            // Upload the new image to Media Service
            var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
            // Convert image DTO to Image Value Object
            var imageConverted = Domain.ValueObjects.Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
            imageUpdated = imageConverted;
        }
        // Check if request does not include properties information, then use the old properties information
        var nameUpdated = request.Name ?? categoryFound.Name;
        var descriptionUpdated = request.Description ?? categoryFound.Description;
        // Update category
        categoryFound.Update(nameUpdated, descriptionUpdated, imageUpdated);
        await _categoryRepository.UpdateAsync(ObjectId.Parse(request.Id), categoryFound, cancellationToken);
        // Return result
        return Result.Success(new Success(CategoryMessage.UpdateCategorySuccessfully.GetMessage().Code, CategoryMessage.UpdateCategorySuccessfully.GetMessage().Message));
    }
}
