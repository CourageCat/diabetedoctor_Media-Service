using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Media;
using MediaService.Domain.Abstractions.Repositories;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Media;

public sealed class UploadImagesCommandHandler : ICommandHandler<UploadImagesCommand, Success<MediaResponse>>
{
    private readonly IMediaService _mediaService;
    private readonly IMediaRepository _mediaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UploadImagesCommandHandler(IMediaService mediaService, IMediaRepository mediaRepository, IUnitOfWork unitOfWork)
    {
        _mediaService = mediaService;
        _mediaRepository = mediaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success<MediaResponse>>> Handle(UploadImagesCommand request, CancellationToken cancellationToken)
    {
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        var imageAddedId = ObjectId.GenerateNewId();
        var imageAdded = Domain.Models.Media.Create(imageAddedId, imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, imageAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
        }catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
        var result = new MediaResponse(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        return Result.Success(new Success<MediaResponse>(MediaMessage.UploadImagesSuccessfully.GetMessage().Code, MediaMessage.UploadImagesSuccessfully.GetMessage().Message, result));
    }
}
