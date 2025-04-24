using MediaService.Contract.Services.BookMark;
using MediaService.Domain.Abstractions.Repositories;
using MediatR;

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
        await RemoveAllPostsFromBookMarkOfUserAsync(request.UserId, cancellationToken);
        return Result.Success(new Success(BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Message));
    }

    public async Task RemoveAllPostsFromBookMarkOfUserAsync(string userId, CancellationToken cancellationToken)
    {
        var postsFromBookMark = await _bookMarkRepository.FindListAsync(x => x.UserId == userId, cancellationToken);
        var ids = postsFromBookMark.Select(x => x.Id).ToList();
        await _bookMarkRepository.DeleteManyAsync(ids, cancellationToken);
    }
}
