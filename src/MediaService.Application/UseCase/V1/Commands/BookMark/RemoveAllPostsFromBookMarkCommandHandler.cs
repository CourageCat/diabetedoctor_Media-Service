using MediaService.Contract.Services.BookMark;
using MediaService.Domain.Abstractions.Repositories;

namespace MediaService.Application.UseCase.V1.Commands.BookMark;
public sealed class RemoveAllPostsFromBookMarkCommandHandler : ICommandHandler<RemoveAllPostsFromBookMarkCommand>
{
    private readonly IBookMarkRepository _bookMarkRepository;
    private readonly IUserRepository _userRepository;

    public RemoveAllPostsFromBookMarkCommandHandler(IBookMarkRepository bookMarkRepository, IUserRepository userRepository)
    {
        _bookMarkRepository = bookMarkRepository;
        _userRepository = userRepository;
    }

    public async Task<Result> Handle(RemoveAllPostsFromBookMarkCommand request, CancellationToken cancellationToken)
    {
        // Check User existed
        var userFound = await _userRepository.FindSingleAsync(x => x.Id.ToString() == request.UserId) ?? throw new UserException.UserNotFoundException();
        // Find all posts from bookmark of user
        var postsFromBookMark = await _bookMarkRepository.FindListAsync(x => x.UserId == request.UserId);
        // Get all Ids from posts
        var ids = postsFromBookMark.Select(x => x.Id).ToList();
        // Remove all posts from bookmark
        await _bookMarkRepository.DeleteManyAsync(ids, cancellationToken);
        // Return Result
        return Result.Success(new Success(BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Message));
    }
}
