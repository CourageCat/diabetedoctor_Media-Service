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

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand, Success>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPostCategoryRepository _postCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IOutboxEventRepository _outboxEventRepository;
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;
    private readonly INormalizeService _normalizeService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository, IPostCategoryRepository postCategoryRepository, IUserRepository userRepository, IMediaRepository mediaRepository, IOutboxEventRepository outboxEventRepository, IMediaService mediaService, IPublisher publisher, INormalizeService normalizeService, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _postCategoryRepository = postCategoryRepository;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
        _outboxEventRepository = outboxEventRepository;
        _mediaService = mediaService;
        _publisher = publisher;
        _normalizeService = normalizeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        // Find the correct list Categories
        var categoryIds = request.CategoryIds.Select(x => ObjectId.Parse(x));
        var existedCategories = (await _categoryRepository.FindListAsync(x => categoryIds.Contains(x.Id), cancellationToken)).ToList();
        // Check if there are existed Category to Update then update, if not then do nothing
        if (existedCategories.Count == 0)
        {
            return Result.Failure<Success>(CategoryErrors.CategoriesNotFoundException);
        }

        var moderatorFound = await _userRepository.ExistAsync(x => x.UserId.Id == request.ModeratorId && x.IsDeleted == false, cancellationToken);
        if (!moderatorFound)
        {
            return Result.Failure<Success>(UserErrors.UserNotFoundException);
        }
        
        var doctorFound = await _userRepository.ExistAsync(x => x.UserId.Id == request.DoctorId && x.IsDeleted == false, cancellationToken);
        if (!doctorFound)
        {
            return Result.Failure<Success>(UserErrors.UserNotFoundException);
        }

        var imageUploaded = await _mediaService.UploadImageAsync(request.Thumbnail.FileName, request.Thumbnail);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);

        // Update Media Collection
        var mediaAddedId = ObjectId.GenerateNewId();
        var mediaAdded = Domain.Models.Media.Create(mediaAddedId, imageConverted.PublicId, imageConverted.PublicUrl, MediaType.Image);

        // Update Post Collection
        var imagesAdded = request.Images.Select(ObjectId.Parse).ToList();
        imagesAdded.Add(mediaAddedId);
        var postAddedId = ObjectId.GenerateNewId();
        var postAdded = Domain.Models.Post.Create(postAddedId, request.Title, _normalizeService.GetNormalizeString(request.Title), request.Content, request.ContentHtml, PostStatus.Pending, imageConverted, imagesAdded, UserId.Of(request.ModeratorId), UserId.Of(request.DoctorId));

        // Update PostCategory Collection
        var postCategoriesAdded = existedCategories.Select(pc =>
        {
            var postCategoryAddedId = ObjectId.GenerateNewId();
            return PostCategory.Create(postCategoryAddedId, postAddedId, pc.Id);
        });

        await _unitOfWork.StartTransactionAsync(cancellationToken);

        try
        {
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _postRepository.CreateAsync(_unitOfWork.ClientSession, postAdded, cancellationToken);
            await _postCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, postCategoriesAdded, cancellationToken);
            // Publish Event
            // var integrationEvent =
            //     OutboxEventExtension.ToOutboxEvent(MediaConstant.PostTopic,
            //         MapToPostCreatedIntegrationEvent(postAdded));
            // await _outboxEventRepository.CreateAsync(_unitOfWork.ClientSession, integrationEvent, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            // Send Event
            //await PublishPostCreatedEvent(postAdded);
            // Return Result
            return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code, PostMessage.CreatePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            var result = await _mediaService.DeleteFileAsync(mediaAdded.PublicId);
            if(result.Error is not null)
            {
                throw;
            }
            throw;
        }
    }

    private PostCreatedIntegrationEvent MapToPostCreatedIntegrationEvent(Domain.Models.Post postModel)
    {
        return new PostCreatedIntegrationEvent{PostId = postModel.Id.ToString(), Title = postModel.Title, Thumbnail = postModel.Thumbnail.PublicUrl};
    }
}
