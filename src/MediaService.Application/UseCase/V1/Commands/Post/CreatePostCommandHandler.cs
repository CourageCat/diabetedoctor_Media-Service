using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MediatR;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaRepository _mediaRepository;
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;
    private readonly INormalizeService _normalizeService;
    private readonly ISearchEngineService<PostSearchDTO> _searchEngineService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository, IUserRepository userRepository, IMediaRepository mediaRepository, IMediaService mediaService, ISearchEngineService<PostSearchDTO> searchEngineService, IPublisher publisher, INormalizeService normalizeService, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _mediaRepository = mediaRepository;
        _mediaService = mediaService;
        _searchEngineService = searchEngineService;
        _publisher = publisher;
        _normalizeService = normalizeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id == ObjectId.Parse(request.CategoryId), cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        var userFound = await _userRepository.FindSingleAsync(x => x.UserId.Id == request.UserId, cancellationToken) ?? throw new UserException.UserNotFoundException();
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        await _unitOfWork.StartTransactionAsync();
        try
        {
            var postAddedId = ObjectId.GenerateNewId();
            var postAdded = Domain.Models.Post.Create(postAddedId, request.Title, _normalizeService.GetNormalizeString(request.Title), request.Content, request.ContentHtml, imageConverted, request.References, categoryFound.Id, userFound.Id);
            await _postRepository.CreateAsync(_unitOfWork.ClientSession, postAdded, cancellationToken);
            // Add Post to Search Engine
            await _searchEngineService.CreateIndexIfNotExistsAsync(nameof(Domain.Models.Post));
            var postSearchAdded = new PostSearchDTO(postAdded.Id.ToString(), postAdded.Title, postAdded.CreatedDate, postAdded.CategoryId.ToString(), postAdded.UserId.ToString());
            var addedSuccess = await _searchEngineService.AddOrUpdate(postSearchAdded);
            // Update Media Collection
            var mediaAddedId = ObjectId.GenerateNewId();
            var mediaAdded = Domain.Models.Media.Create(mediaAddedId, imageConverted.PublicId, imageConverted.PublicUrl);
            await _mediaRepository.CreateAsync(_unitOfWork.ClientSession, mediaAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            // Send Event
            //await PublishPostCreatedEvent(postAdded);
            // Return Result
            return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code, PostMessage.CreatePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }

    private async Task PublishPostCreatedEvent(Domain.Models.Post postModel)
    {
        // Send Event
        var postCreatedEvent = new PostCreatedEvent(postModel.Id.ToString(), postModel.Title, postModel.Image.PublicUrl);
        await _publisher.Publish(postCreatedEvent);
    }
}
