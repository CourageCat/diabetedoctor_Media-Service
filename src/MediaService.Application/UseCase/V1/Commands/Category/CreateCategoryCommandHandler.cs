using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MediatR;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand>
{
    private readonly IRepositoryBase<Domain.Models.Category> _categoryRepository;
    private readonly IMediaService _mediaService;

    public CreateCategoryCommandHandler(IRepositoryBase<Domain.Models.Category> categoryRepository, IMediaService mediaService)
    {
        _categoryRepository = categoryRepository;
        _mediaService = mediaService;
    }

    public async Task<Result> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        // Checking if duplicated category name in request
        var existedCategoryByName = await _categoryRepository.FindSingleAsync(c => c.Name == request.Name, cancellationToken);
        if (existedCategoryByName != null)
        {
            throw new CategoryException.CategoryNameExistException();
        }
        // Upload image to Media Service and get Url
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        // Convert image DTO to Image Value Object
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        // Convert all request data to category model
        var categoryAdded = MediaService.Domain.Models.Category.Create(request.Name, request.Description, imageConverted);
        // Create Category
        await _categoryRepository.CreateAsync(categoryAdded, cancellationToken);
        // Return Result
        return Result.Success(new Success(CategoryMessage.CreateCategorySuccessfully.GetMessage().Code, CategoryMessage.CreateCategorySuccessfully.GetMessage().Message));
    }
}
