using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMediaService _mediaService;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IMediaService mediaService, IUnitOfWork unitOfWork)
    {
        _categoryRepository = categoryRepository;
        _mediaService = mediaService;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id == ObjectId.Parse(request.Id), cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        await _mediaService.DeleteFileAsync(categoryFound.Image.PublicId);
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _categoryRepository.DeleteAsync(_unitOfWork.ClientSession, ObjectId.Parse(request.Id), cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
        return Result.Success(new Success(CategoryMessage.DeleteCategorySuccessfully.GetMessage().Code, CategoryMessage.DeleteCategorySuccessfully.GetMessage().Message));
    }
}
