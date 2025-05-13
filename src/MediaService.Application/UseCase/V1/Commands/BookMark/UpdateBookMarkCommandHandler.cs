using MediaService.Contract.Services.BookMark;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.BookMark;
public sealed class UpdateBookMarkCommandHandler : ICommandHandler<UpdateBookMarkCommand>
{
    private readonly IBookMarkRepository _bookMarkRepository;
    private readonly IPostRepository _postRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateBookMarkCommandHandler(IBookMarkRepository bookMarkRepository, IPostRepository postRepository, IUnitOfWork unitOfWork)
    {
        _bookMarkRepository = bookMarkRepository;
        _postRepository = postRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(UpdateBookMarkCommand request, CancellationToken cancellationToken)
    {
        var postFound = await _postRepository.FindSingleAsync(x => x.Id == ObjectId.Parse(request.PostId), cancellationToken) ?? throw new PostException.PostNotFoundException();
        var addedBookMark = await _bookMarkRepository.FindSingleAsync(x => x.PostId == ObjectId.Parse(request.PostId) && x.UserId == UserId.Of(request.UserId), cancellationToken);
        try
        {
            await _unitOfWork.StartTransactionAsync();
            // User has not added post to BookMark => Add post to BookMark
            if (addedBookMark == null)
            {
                var bookMarkAddedId = ObjectId.GenerateNewId();
                var bookMarkAdded = Domain.Models.BookMark.Create(bookMarkAddedId, postFound.Id, UserId.Of(request.UserId));
                await _bookMarkRepository.CreateAsync(_unitOfWork.ClientSession, bookMarkAdded, cancellationToken);
                await _unitOfWork.CommitTransactionAsync();
                return Result.Success(new Success(BookMarkMessage.AddPostToBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.AddPostToBookMarkSuccessfully.GetMessage().Message));
            }
            // User has already added post to BookMark => Remove post from BookMark
            await _bookMarkRepository.DeleteAsync(_unitOfWork.ClientSession, addedBookMark.Id, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
            return Result.Success(new Success(BookMarkMessage.RemovePostFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.RemovePostFromBookMarkSuccessfully.GetMessage().Message));
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
