using LinqKit;
using MediaService.Application.Helper;
using MediaService.Contract.Common.Constant.Event;
using MediaService.Contract.Common.DomainErrors;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.EventBus.Events.PostIntegrationEvents;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Enums;
using MediaService.Domain.Models;
using MediaService.Domain.ValueObjects;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Commands.Post;

public sealed class UpdateDraftPostCommandHandler : ICommandHandler<UpdateDraftPostCommand, Success>
{
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateDraftPostCommandHandler(IPostRepository postRepository, IUserRepository userRepository,
        IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(UpdateDraftPostCommand request, CancellationToken cancellationToken)
    {
        var postFound = await _postRepository.FindSingleAsync(x => x.Id == request.Id, cancellationToken);
        if (postFound is null)
        {
            return Result.Failure<Success>(PostErrors.PostNotFound);
        }

        if (postFound.Status != PostStatus.Drafted)
        {
            return Result.Failure<Success>(PostErrors.PostHasAlreadyBeenPublishedException);
        }

        var moderatorFound =
            await _userRepository.ExistAsync(x => x.UserId.Id == request.ModeratorId && x.IsDeleted == false,
                cancellationToken);
        if (!moderatorFound)
        {
            return Result.Failure<Success>(UserErrors.UserNotFoundException);
        }

        if (postFound.ModeratorId == UserId.Of(request.ModeratorId))
        {
            return Result.Failure<Success>(PostErrors.PostIsNotBelongToStaffException);
        }

        var updateDefinition = Builders<Domain.Models.Post>.Update
            .Set(x => x.Content, request.Content)
            .Set(x => x.ContentHtml, request.ContentHtml)
            .Set(x => x.Images, request.Images.Count != 0 ? request.Images.Select(ObjectId.Parse).ToList() : new List<ObjectId>());

        await _unitOfWork.StartTransactionAsync(cancellationToken);

        try
        {
            await _postRepository.UpdateFieldsAsync(_unitOfWork.ClientSession, request.Id, updateDefinition,
                cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            return Result.Success(new Success(PostMessage.UpdateDraftPostSuccessfully.GetMessage().Code,
                PostMessage.UpdateDraftPostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }
    }
}