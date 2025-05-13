using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text.RegularExpressions;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class CreateCategoryCommandHandler : ICommandHandler<CreateCategoryCommand>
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

    public async Task<Result> Handle(CreateCategoryCommand request, CancellationToken cancellationToken)
    {
        // Checking if duplicated category name in request
        var existedCategoryByName = await _categoryRepository
            .FindSingleAsync(c => Regex.IsMatch(c.Name, $"^{Regex.Escape(request.Name)}$", RegexOptions.IgnoreCase), cancellationToken);
        if (existedCategoryByName != null)
        {
            throw new CategoryException.CategoryNameExistException();
        }
        // Upload image to Media Service and get Url
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        await _unitOfWork.StartTransactionAsync();
        try
        {
            var categoryAddedId = ObjectId.GenerateNewId();
            var categoryAdded = Domain.Models.Category.Create(categoryAddedId, request.Name, request.Description, imageConverted);
            await _categoryRepository.CreateAsync(_unitOfWork.ClientSession, categoryAdded, cancellationToken);
            // Update Media Collection
            var mediaAddedId = ObjectId.GenerateNewId();
            var mediaAdded = Domain.Models.Media.Create(mediaAddedId, imageConverted.PublicId, imageConverted.PublicUrl);
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            return Result.Success(new Success(CategoryMessage.CreateCategorySuccessfully.GetMessage().Code, CategoryMessage.CreateCategorySuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
