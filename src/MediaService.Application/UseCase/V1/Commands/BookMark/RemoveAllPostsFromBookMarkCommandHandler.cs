using MediaService.Contract.Services.BookMark;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;

namespace MediaService.Application.UseCase.V1.Commands.BookMark;
public sealed class RemoveAllPostsFromBookMarkCommandHandler : ICommandHandler<RemoveAllPostsFromBookMarkCommand>
{
    private readonly IBookMarkRepository _bookMarkRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveAllPostsFromBookMarkCommandHandler(IBookMarkRepository bookMarkRepository, IUnitOfWork unitOfWork)
    {
        _bookMarkRepository = bookMarkRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(RemoveAllPostsFromBookMarkCommand request, CancellationToken cancellationToken)
    {
        var postsFromBookMark = await _bookMarkRepository.FindListAsync(x => x.UserId == UserId.Of(request.UserId), cancellationToken);
        var ids = postsFromBookMark.Select(x => x.Id).ToList();
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _bookMarkRepository.DeleteManyAsync(_unitOfWork.ClientSession, ids, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            return Result.Success(new Success(BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.RemoveAllPostsFromBookMarkSuccessfully.GetMessage().Message));
        } 
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
