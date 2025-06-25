using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Media;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Enums;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Media;

public sealed class UploadImagesCommandHandler : ICommandHandler<UploadImagesCommand, Success<IEnumerable<MediaResponse>>>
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

    public async Task<Result<Success<IEnumerable<MediaResponse>>>> Handle(UploadImagesCommand request, CancellationToken cancellationToken)
    {
        var imagesUploaded = await _mediaService.UploadImagesAsync(request.Images.Select(i => i.Image).ToList());
        var imagesAdded = imagesUploaded.Select(i =>
        {
            var imageAddedId = ObjectId.GenerateNewId();
            return Domain.Models.Media.Create(imageAddedId, i.PublicImageId, i.ImageUrl, MediaType.Image);
        }).ToList();
        await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            await _mediaRepository.CreateManyAsync(_unitOfWork.ClientSession, imagesAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }
        var result = new List<MediaResponse>();
        for(var i = 0; i < imagesAdded.Count(); i++)
        {
            result.Add(new MediaResponse(imagesAdded.ToList()[i].Id.ToString(), imagesAdded.ToList()[i].PublicId, imagesAdded.ToList()[i].PublicUrl, request.Images[i].Key));
        }
        return Result.Success(new Success<IEnumerable<MediaResponse>>(MediaMessage.UploadImagesSuccessfully.GetMessage().Code, MediaMessage.UploadImagesSuccessfully.GetMessage().Message, result));
    }
}
