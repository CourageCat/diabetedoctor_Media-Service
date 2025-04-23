using MediaService.Contract.Services.BookMark;
using MediaService.Domain.Abstractions.Repositories;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.BookMark;
public sealed class UpdateBookMarkCommandHandler : ICommandHandler<UpdateBookMarkCommand>
{
    private readonly IBookMarkRepository _bookMarkRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUserRepository _userRepository;

    public UpdateBookMarkCommandHandler(IBookMarkRepository bookMarkRepository, IPostRepository postRepository, IUserRepository userRepository)
    {
        _bookMarkRepository = bookMarkRepository;
        _postRepository = postRepository;
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(UpdateBookMarkCommand request, CancellationToken cancellationToken)
    {
        // Check Post existed
        var postFound = await _postRepository.FindSingleAsync(x => x.Id.ToString() == request.PostId, cancellationToken) ?? throw new PostException.PostNotFoundException();
        // Check User existed
        //var userFound = await _userRepository.FindSingleAsync(x => x.Id.ToString() == request.UserId, cancellationToken) ?? throw new UserException.UserNotFoundException();
        // Check if User has already added post to BookMark
        var addedBookMark = await _bookMarkRepository.FindSingleAsync(x => x.PostId.ToString() == request.PostId && x.UserId.ToString() == request.UserId);
        // User has not added post to BookMark => Add post to BookMark
        if(addedBookMark == null)
        {
            // Convert request to BookMark model
            var bookMarkAdded = Domain.Models.BookMark.Create(postFound.Id, request.UserId);
            await _bookMarkRepository.CreateAsync(bookMarkAdded, cancellationToken);
            // Return Result
            return Result.Success(new Success(BookMarkMessage.AddPostToBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.AddPostToBookMarkSuccessfully.GetMessage().Message));
        }
        // User has already added post to BookMark => Remove post from BookMark
        await _bookMarkRepository.DeleteAsync(addedBookMark.Id, cancellationToken);
        // Return Result
        return Result.Success(new Success(BookMarkMessage.RemovePostFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.RemovePostFromBookMarkSuccessfully.GetMessage().Message));
    }
}
