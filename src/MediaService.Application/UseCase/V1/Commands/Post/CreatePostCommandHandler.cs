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

public sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand, Success>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPostCategoryRepository _postCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IMediaService _mediaService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository,
        IPostCategoryRepository postCategoryRepository, IUserRepository userRepository,
        IMediaRepository mediaRepository, IMediaService mediaService, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _postCategoryRepository = postCategoryRepository;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
        _mediaService = mediaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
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

        if (postFound.ModeratorId.Id == request.ModeratorId)
        {
            return Result.Failure<Success>(PostErrors.PostIsNotBelongToStaffException);
        }

        // Image
        var imageUploaded = await _mediaService.UploadImageAsync(request.Thumbnail.Name, request.Thumbnail);
        var imageAddedId = ObjectId.GenerateNewId();
        request.Images.Add(imageAddedId.ToString());
        var mediaAdded = Domain.Models.Media.Create(imageAddedId, imageUploaded.PublicImageId, imageUploaded.ImageUrl,
            MediaType.Image);

        // Post Categories
        var categoryIds = request.CategoryIds.Select(x => ObjectId.Parse(x));
        var existedCategories =
            (await _categoryRepository.FindListAsync(x => categoryIds.Contains(x.Id), cancellationToken)).ToList();
        if (existedCategories.Count == 0)
        {
            return Result.Failure<Success>(CategoryErrors.CategoriesNotFoundException);
        }

        var postCategoriesAdded = existedCategories.Select(pc =>
        {
            var postCategoryAddedId = ObjectId.GenerateNewId();
            return PostCategory.Create(postCategoryAddedId, postFound.Id, pc.Id);
        }).ToList();
        
        var doctorFound =
            await _userRepository.ExistAsync(x => x.UserId.Id == request.DoctorId && x.IsDeleted == false,
                cancellationToken);
        if (!doctorFound)
        {
            return Result.Failure<Success>(UserErrors.UserNotFoundException);
        }

        var updateDefinition = Builders<Domain.Models.Post>.Update
            .Set(x => x.Title, request.Title)
            .Set(x => x.TitleNormalize, Normalize.GetNormalizeString(request.Title))
            .Set(x => x.Content, request.Content)
            .Set(x => x.ContentHtml, request.ContentHtml)
            .Set(x => x.Thumbnail, Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl))
            .Set(x => x.Images, request.Images.Count != 0 ? request.Images.Select(ObjectId.Parse).ToList() : new List<ObjectId>())
            .Set(x => x.Content, request.Content)
            .Set(x => x.DoctorId, UserId.Of(request.DoctorId))
            .Set(x => x.Status, PostStatus.Pending);


        await _unitOfWork.StartTransactionAsync(cancellationToken);

        try
        {
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _postCategoryRepository.DeleteAllAsync(_unitOfWork.ClientSession, cancellationToken);
            await _postCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, postCategoriesAdded,
                cancellationToken);
            await _postRepository.UpdateFieldsAsync(_unitOfWork.ClientSession, request.Id, updateDefinition,
                cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            
            // Return Result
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
}