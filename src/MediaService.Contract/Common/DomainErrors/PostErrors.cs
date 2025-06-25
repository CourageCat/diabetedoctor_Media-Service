using MediaService.Contract.Common.Messages;

namespace MediaService.Contract.Common.DomainErrors;

public static class PostErrors
{
    public static readonly Error PostNotFound = Error.NotFound(PostMessage.PostNotFoundException.GetMessage().Code,
        PostMessage.PostNotFoundException.GetMessage().Message);
}