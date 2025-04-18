using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MediatR;
using UserService.Contract.Services.Hospital;
using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class CreatePostCommandHandler : ICommandHandler<CreatePostCommand>
{
    private readonly IPostRepository _postRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMediaService _mediaService;
    private readonly IPublisher _publisher;

    public CreatePostCommandHandler(IPostRepository postRepository, ICategoryRepository categoryRepository, IUserRepository userRepository, IMediaService mediaService, IPublisher publisher)
    {
        _postRepository = postRepository;
        _categoryRepository = categoryRepository;
        _userRepository = userRepository;
        _mediaService = mediaService;
        _publisher = publisher;
    }

    public async Task<Result> Handle(CreatePostCommand request, CancellationToken cancellationToken)
    {
        // Check Category existed
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id.ToString() == request.CategoryId, cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        // Check User existed
        var userFound = await _userRepository.FindSingleAsync(x => x.Id == request.UserId, cancellationToken) ?? throw new UserException.UserNotFoundException();
        // Upload image to Media Service and get Url
        var imageUploaded = await _mediaService.UploadImageAsync(request.Image.Name, request.Image);
        // Convert image DTO to Image Value Object
        var imageConverted = Image.Of(imageUploaded.PublicImageId, imageUploaded.ImageUrl);
        // Convert all request data to blog model
        var postAdded = Domain.Models.Post.Create(request.Title, request.Content, imageConverted, request.References, categoryFound.Id, userFound.Id);
        // Create Blog
        await _postRepository.CreateAsync(postAdded, cancellationToken);
        // Send Event
        //await SendEventToKafka(postAdded, categoryFound);
        // Return Result
        return Result.Success(new Success(PostMessage.CreatePostSuccessfully.GetMessage().Code, PostMessage.CreatePostSuccessfully.GetMessage().Message));
    }

    //public async Task SendEventToKafka(Domain.Models.Post postModel, Domain.Models.Category categoryModel)
    //{
    //    // Send Event
    //    var categoryDTO = new CategoryDTO
    //    {
    //        Id = categoryModel.Id.ToString(),
    //        Name = categoryModel.Name,
    //        PublicUrl = categoryModel.Image.PublicUrl
    //    };
    //    var userDTO = new UserDTO
    //    {
    //        Id = postModel.UserId,
    //        FullName = postModel.User.FullName,
    //        PublicUrl = postModel.Image.PublicUrl
    //    };
    //    var postCreatedEvent = new PostCreatedEvent(postModel.Id.ToString(), postModel.Title, postModel.Image.PublicUrl, postModel.CreatedDate.Value, categoryDTO, userDTO);
    //    await _publisher.Publish(postCreatedEvent);
    //}
}
