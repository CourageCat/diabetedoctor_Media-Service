using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Media;

namespace MediaService.Application.UseCase.V1.Commands.Media;

public sealed class UploadImagesCommandHandler : ICommandHandler<UploadImagesCommand, Success<IEnumerable<MediaResponse>>>
{
    private readonly IMediaService _mediaService;

    public UploadImagesCommandHandler(IMediaService mediaService)
    {
        _mediaService = mediaService;
    }

    public async Task<Result<Success<IEnumerable<MediaResponse>>>> Handle(UploadImagesCommand request, CancellationToken cancellationToken)
    {
        var imagesUploaded = await _mediaService.UploadImagesAsync(request.Images);
        var result = imagesUploaded.Select(x => new MediaResponse(x.PublicImageId, x.ImageUrl));
        return Result.Success(new Success<IEnumerable<MediaResponse>>(MediaMessage.UploadImagesSuccessfully.GetMessage().Code, MediaMessage.UploadImagesSuccessfully.GetMessage().Message, result));
    }
}
