using MediaService.Contract.Common.Messages;

namespace MediaService.Contract.Common.DomainErrors;

public static class MediaErrors
{
    public static readonly Error ImageNotFoundException = Error.NotFound(MediaMessage.ImageNotFoundException.GetMessage().Code,
        MediaMessage.ImageNotFoundException.GetMessage().Message);
    public static readonly Error ImagesNotFoundException = Error.NotFound(MediaMessage.ImagesNotFoundException.GetMessage().Code,
        MediaMessage.ImagesNotFoundException.GetMessage().Message);
    public static readonly Error UploadImagesFailedException = Error.NotFound(MediaMessage.UploadImagesFailedException.GetMessage().Code,
        MediaMessage.UploadImagesFailedException.GetMessage().Message);
}