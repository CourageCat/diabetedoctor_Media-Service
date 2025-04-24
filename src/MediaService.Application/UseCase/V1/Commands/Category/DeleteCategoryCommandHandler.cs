using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions.Repositories;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Category;

public sealed class DeleteCategoryCommandHandler : ICommandHandler<DeleteCategoryCommand>
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly IMediaService _mediaService;

    public DeleteCategoryCommandHandler(ICategoryRepository categoryRepository, IMediaService mediaService)
    {
        _categoryRepository = categoryRepository;
        _mediaService = mediaService;
    }

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var categoryFound = await _categoryRepository.FindSingleAsync(x => x.Id.ToString() == request.Id, cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        await _mediaService.DeleteFileAsync(categoryFound.Image.PublicId);
        await _categoryRepository.DeleteAsync(ObjectId.Parse(request.Id), cancellationToken);
        return Result.Success(new Success(CategoryMessage.DeleteCategorySuccessfully.GetMessage().Code, CategoryMessage.DeleteCategorySuccessfully.GetMessage().Message));
    }
}
