using MediaService.Contract.Common.DomainErrors;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Enums;

namespace MediaService.Application.UseCase.V1.Commands.Post;

public sealed class PublishPostCommandHandler : ICommandHandler<PublishPostCommand, Success> 
{
    private readonly IPostRepository _postRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public PublishPostCommandHandler(IPostRepository postRepository, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<Result<Success>> Handle(PublishPostCommand request, CancellationToken cancellationToken)
    {
        var postFound = await _postRepository.FindSingleAsync(post => post.Id == request.Id,  cancellationToken);
        if (postFound is null)
        {
            return Result.Failure<Success>(PostErrors.PostNotFound);
        }

        if (postFound.Status != PostStatus.Drafted)
        {
            return Result.Failure<Success>(PostErrors.PostHasAlreadyBeenPublishedException);
        }

        await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            postFound.UpdateStatusPost(PostStatus.Pending, null);
            await _postRepository.UpdateAsync(_unitOfWork.ClientSession, postFound.Id, postFound, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception e)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }
        return Result.Success(new Success(PostMessage.PublishedPostSuccessfully.GetMessage().Code, PostMessage.PublishedPostSuccessfully.GetMessage().Message));
    }
}