using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;
using MediaService.Contract.Common.DomainErrors;
using MediaService.Domain.Enums;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand, Success>
{
    private readonly IRepositoryBase<Domain.Models.Category> _categoryRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IMediaService _mediaService;
    private readonly IUnitOfWork _unitOfWork;

    public CreateCategoryCommandHandler(IRepositoryBase<Domain.Models.Category> categoryRepository, IMediaRepository mediaRepository, IMediaService mediaService, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _mediaRepository = mediaRepository;
        _mediaService = mediaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        // Checking if duplicated category name in request
        var existedCategoryByName = await _categoryRepository
            .ExistAsync(c => Regex.IsMatch(c.Name, $"^{Regex.Escape(request.Name)}$", RegexOptions.IgnoreCase), cancellationToken);
        if (!existedCategoryByName)
        {
            return Result.Failure<Success>(CategoryErrors.CategoryNameExistException);
        }
        // Upload image to Media Service and get Url
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.FileName, request.Image);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            var categoryAddedId = ObjectId.GenerateNewId();
            var categoryAdded = Domain.Models.Category.Create(categoryAddedId, request.Name, request.Description, imageConverted);
            await _categoryRepository.CreateAsync(_unitOfWork.ClientSession, categoryAdded, cancellationToken);
            // Update Media Collection
            var mediaAddedId = ObjectId.GenerateNewId();
            var mediaAdded = Domain.Models.Media.Create(mediaAddedId, imageConverted.PublicId, imageConverted.PublicUrl, MediaType.Image);
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }
        return Result.Success(new Success(CategoryMessage.CreateCategorySuccessfully.GetMessage().Code, CategoryMessage.CreateCategorySuccessfully.GetMessage().Message));
    }
}
