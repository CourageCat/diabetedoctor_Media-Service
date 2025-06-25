using MediaService.Contract.Common.Messages;

namespace MediaService.Contract.Common.DomainErrors;

public static class MediaErrors
{
    public static readonly Error ImageNotFoundException = Error.NotFound(MediaMessage.ImageNotFoundException.GetMessage().Code,
        MediaMessage.ImageNotFoundException.GetMessage().Message);
}