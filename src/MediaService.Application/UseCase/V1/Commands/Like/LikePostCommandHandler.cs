using MediaService.Contract.Services.Like;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Like;
public sealed class LikePostCommandHandler : ICommandHandler<LikePostCommand>
{
    private readonly ILikeRepository _postLikeRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LikePostCommandHandler(ILikeRepository postLikeRepository, IPostRepository postRepository, IUnitOfWork unitOfWork)
    {
        _postLikeRepository = postLikeRepository;
        _postRepository = postRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(LikePostCommand request, CancellationToken cancellationToken)
    {
        var postFound = await _postRepository.FindSingleAsync(x => x.Id == ObjectId.Parse(request.PostId), cancellationToken) ?? throw new PostException.PostNotFoundException();
        var likedPostFound = await _postLikeRepository.FindSingleAsync(x => x.PostId == ObjectId.Parse(request.PostId) && x.UserId == UserId.Of(request.UserId), cancellationToken);
        try
        {
            await _unitOfWork.StartTransactionAsync();
            // User has not liked post => Like post
            if (likedPostFound == null)
            {
                var likedPostId = ObjectId.GenerateNewId();
                var likedPost = Domain.Models.Like.Create(likedPostId, postFound.Id, UserId.Of(request.UserId));
                await _postLikeRepository.CreateAsync(_unitOfWork.ClientSession, likedPost, cancellationToken);
                // Update View for Post
                postFound.UpdateLikePost(true);
                await _postRepository.UpdateAsync(_unitOfWork.ClientSession, postFound.Id, postFound, cancellationToken); 
                await _unitOfWork.CommitTransactionAsync();
                return Result.Success(new Success(LikeMessage.LikePostSuccessfully.GetMessage().Code, LikeMessage.LikePostSuccessfully.GetMessage().Message));
            }
            // User has already liked post => Unlike post
            await _postLikeRepository.DeleteAsync(_unitOfWork.ClientSession, likedPostFound.Id, cancellationToken);
            // Update View for Post
            postFound.UpdateLikePost(false);
            await _postRepository.UpdateAsync(_unitOfWork.ClientSession, postFound.Id, postFound, cancellationToken); 
            await _unitOfWork.CommitTransactionAsync();
            return Result.Success(new Success(LikeMessage.UnLikePostSuccessfully.GetMessage().Code, LikeMessage.UnLikePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
