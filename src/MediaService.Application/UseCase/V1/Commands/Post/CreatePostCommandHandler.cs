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
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;
    private readonly INormalizeService _normalizeService;
    private readonly IUnitOfWork _unitOfWork;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository, IUserRepository userRepository, IMediaService mediaService, IPublisher publisher, INormalizeService normalizeService, IUnitOfWork unitOfWork)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _mediaService = mediaService;
        _publisher = publisher;
        _normalizeService = normalizeService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id.ToString() == request.CategoryId, cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        var userFound = await _userRepository.FindSingleAsync(x => x.Id == request.UserId, cancellationToken) ?? throw new UserException.UserNotFoundException();
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        var postAddedId = ObjectId.GenerateNewId();
        var postAdded = Domain.Models.Post.Create(postAddedId, request.Title, _normalizeService.GetNormalizeString(request.Title), request.Content, request.ContentHtml, imageConverted, request.References, categoryFound.Id, userFound.Id);
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _postRepository.CreateAsync(_unitOfWork.ClientSession, postAdded, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            // Send Event
            await SendEventToKafka(postAdded, categoryFound, userFound);
            // Return Result
            return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code, PostMessage.CreatePostSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }

    public async Task SendEventToKafka(Domain.Models.Post postModel, Domain.Models.Category categoryModel, Domain.Models.User userModel)
    {
        // Send Event
        var postCreatedEvent = new PostCreatedEvent(postModel.Id.ToString(), postModel.Title, postModel.Image.PublicUrl, postModel.CreatedDate, categoryModel.Id.ToString(), categoryModel.Name, categoryModel.Image.PublicUrl, userModel.Id, userModel.FullName, userModel.PublicUrl);
        await _publisher.Publish(postCreatedEvent);
    }
}
