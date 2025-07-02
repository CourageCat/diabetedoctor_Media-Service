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

public sealed class UpdatePostCommandHandler : ICommandHandler<UpdatePostCommand, Success>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPostCategoryRepository _postCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IOutboxEventRepository _outboxEventRepository;
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository,
        IPostCategoryRepository postCategoryRepository, IUserRepository userRepository,
        IMediaRepository mediaRepository, IOutboxEventRepository outboxEventRepository, IMediaService mediaService,
        IPublisher publisher, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _postCategoryRepository = postCategoryRepository;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
        _outboxEventRepository = outboxEventRepository;
        _mediaService = mediaService;
        _publisher = publisher;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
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

        var updates = new List<UpdateDefinition<Domain.Models.Post>>();
        updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Status, request.IsDraft ? PostStatus.Drafted : PostStatus.Pending));
        if (!string.IsNullOrEmpty(request.Title))
        {
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Title,
                request.Title));
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.TitleNormalize,
                Normalize.GetNormalizeString(request.Title)));
        }

        if (!string.IsNullOrEmpty(request.Content))
        {
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Content,
                request.Content));
        }

        if (!string.IsNullOrEmpty(request.ContentHtml))
        {
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.ContentHtml,
                request.ContentHtml));
        }

        var mediaAdded = new Domain.Models.Media();
        if (request.Thumbnail != null)
        {
            if (!string.IsNullOrEmpty(postFound.Thumbnail.PublicUrl))
            {
                await _mediaService.DeleteFileAsync(postFound.Thumbnail.PublicId);
            }
            var imageUploaded = await _mediaService.UploadImageAsync(request.Thumbnail.Name, request.Thumbnail);
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Thumbnail,
                Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl)));
            var imageAddedId = ObjectId.GenerateNewId();
            request.Images.Add(imageAddedId.ToString());
            mediaAdded = Domain.Models.Media.Create(imageAddedId, imageUploaded.PublicImageId, imageUploaded.ImageUrl, MediaType.Image);
        }

        var postCategoriesAdded = new List<PostCategory>();
        if (request.CategoryIds.Count != 0)
        {
            var categoryIds = request.CategoryIds.Select(x => ObjectId.Parse(x));
            var existedCategories =
                (await _categoryRepository.FindListAsync(x => categoryIds.Contains(x.Id), cancellationToken)).ToList();
            // Check if there are existed Category to Update then update, if not then do nothing
            if (existedCategories.Count == 0)
            {
                return Result.Failure<Success>(CategoryErrors.CategoriesNotFoundException);
            }

            // Update PostCategory Collection
            postCategoriesAdded.AddRange(existedCategories.Select(pc =>
            {
                var postCategoryAddedId = ObjectId.GenerateNewId();
                return PostCategory.Create(postCategoryAddedId, postFound.Id, pc.Id);
            }).ToList());
        }

        if (request.Images.Count != 0)
        {
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Images,
                request.Images.Select(ObjectId.Parse).ToList()));
        }

        if (!string.IsNullOrEmpty(request.DoctorId))
        {
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.Content,
                request.Content));
        }

        if (!string.IsNullOrEmpty(request.DoctorId))
        {
            var doctorFound =
                await _userRepository.ExistAsync(x => x.UserId.Id == request.DoctorId && x.IsDeleted == false,
                    cancellationToken);
            if (!doctorFound)
            {
                return Result.Failure<Success>(UserErrors.UserNotFoundException);
            }
            updates.Add(Builders<Domain.Models.Post>.Update.Set(x => x.DoctorId,
                UserId.Of(request.DoctorId)));
        }
        var updateDefinition = Builders<Domain.Models.Post>.Update.Combine(updates);

        await _unitOfWork.StartTransactionAsync(cancellationToken);

        try
        {
            if (request.Thumbnail != null)
            {
                // Update Media Collection
                await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            }

            if (request.CategoryIds.Count != 0)
            {
                await _postCategoryRepository.DeleteAllAsync(_unitOfWork.ClientSession, cancellationToken);
                await _postCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, postCategoriesAdded,
                    cancellationToken);
            }

            await _postRepository.UpdateFieldsAsync(_unitOfWork.ClientSession, request.Id, updateDefinition, cancellationToken);
            
            // Publish Event
            // var integrationEvent =
            //     OutboxEventExtension.ToOutboxEvent(MediaConstant.PostTopic,
            //         MapToPostCreatedIntegrationEvent(postAdded));
            // await _outboxEventRepository.CreateAsync(_unitOfWork.ClientSession, integrationEvent, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            // Send Event
            //await PublishPostCreatedEvent(postAdded);
            // Return Result
            if (request.IsDraft)
            {
                return Result.Success(new Success(PostMessage.UpdatePostSuccessfully.GetMessage().Code,
                    PostMessage.UpdatePostSuccessfully.GetMessage().Message));
            }
            return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code,
                PostMessage.CreatePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            var result = await _mediaService.DeleteFileAsync(mediaAdded.PublicId);
            if (result.Error is not null)
            {
                throw;
            }

            throw;
        }
    }

    private PostCreatedIntegrationEvent MapToPostCreatedIntegrationEvent(Domain.Models.Post postModel)
    {
        return new PostCreatedIntegrationEvent
            { PostId = postModel.Id.ToString(), Title = postModel.Title, Thumbnail = postModel.Thumbnail.PublicUrl };
    }
}