using LinqKit;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Domain.ValueObjects;
using MediatR;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IPostCategoryRepository _postCategoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;
    private readonly INormalizeService _normalizeService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository, IPostCategoryRepository postCategoryRepository, IUserRepository userRepository, IMediaRepository mediaRepository, IMediaService mediaService, IPublisher publisher, INormalizeService normalizeService, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _postCategoryRepository = postCategoryRepository;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
        _mediaService = mediaService;
        _publisher = publisher;
        _normalizeService = normalizeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        // Find the correct list Categories
        var categoryIds = request.CategoryIds.Select(x => ObjectId.Parse(x));
        var existedCategories = await _categoryRepository.FindListAsync(x => categoryIds.Contains(x.Id), cancellationToken);
        // Check if there are existed Category to Update then update, if not then do nothing
        if (!existedCategories.Any())
        {
            throw new CategoryException.CategoriesNotFoundException();
        }

        var moderatorFound = await _userRepository.ExistAsync(x => x.UserId.Id == request.ModeratorId, cancellationToken);
        if (!moderatorFound)
        {

        }
        
        var doctorFound = await _userRepository.ExistAsync(x => x.UserId.Id == request.DoctorId, cancellationToken);
        if (!doctorFound)
        {

        }

        var imageUploaded = await _mediaService.UploadImageAsync(request.Thumbnail.Name, request.Thumbnail);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);

        // Update Media Collection
        var mediaAddedId = ObjectId.GenerateNewId();
        var mediaAdded = Domain.Models.Media.Create(mediaAddedId, imageConverted.PublicId, imageConverted.PublicUrl, Contract.Enumarations.Media.Type.Image);

        // Update Post Collection
        var imagesAdded = request.Images.Select(i => ObjectId.Parse(i)).ToList();
        imagesAdded.Add(mediaAddedId);
        var postAddedId = ObjectId.GenerateNewId();
        var postAdded = Domain.Models.Post.Create(postAddedId, request.Title, _normalizeService.GetNormalizeString(request.Title), request.Content, request.ContentHtml, Status.Pending, imageConverted, imagesAdded, UserId.Of(request.ModeratorId), UserId.Of(request.DoctorId));

        // Update PostCategory Collection
        var postCategoriesAdded = existedCategories.Select(pc =>
        {
            var postCategoryAddedId = ObjectId.GenerateNewId();
            return PostCategory.Create(postCategoryAddedId, postAddedId, pc.Id);
        });

        await _unitOfWork.StartTransactionAsync();

        try
        {
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _postRepository.CreateAsync(_unitOfWork.ClientSession, postAdded, cancellationToken);
            await _postCategoryRepository.CreateManyAsync(_unitOfWork.ClientSession, postCategoriesAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            // Send Event
            //await PublishPostCreatedEvent(postAdded);
            // Return Result
            return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code, PostMessage.CreatePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            var result = await _mediaService.DeleteFileAsync(mediaAdded.PublicId);
            if(result.Error is not null)
            {
                throw;
            }
            throw;
        }
    }

    private async Task PublishPostCreatedEvent(Domain.Models.Post postModel)
    {
        // Send Event
        var postCreatedEvent = new PostCreatedEvent(postModel.Id.ToString(), postModel.Title, postModel.Thumbnail.PublicUrl);
        await _publisher.Publish(postCreatedEvent);
    }
}
