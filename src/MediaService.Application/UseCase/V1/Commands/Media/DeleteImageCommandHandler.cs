using MediaService.Contract.Common.DomainErrors;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Media;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Enums;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Media;

public sealed class DeleteImageCommandHandler : ICommandHandler<DeleteImageCommand, Success>
{
    private readonly IMediaService _mediaService;
    private readonly IMediaRepository _mediaRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteImageCommandHandler(IMediaService mediaService, IMediaRepository mediaRepository, IUnitOfWork unitOfWork)
    {
        _mediaService = mediaService;
        _mediaRepository = mediaRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success>> Handle(DeleteImageCommand request, CancellationToken cancellationToken)
    {
        var imageFound = await _mediaRepository.FindSingleAsync(image => image.Id == request.ImageId, cancellationToken);
        if (imageFound is null)
        {
            return Result.Failure<Success>(MediaErrors.ImageNotFoundException);
        }

        await _unitOfWork.StartTransactionAsync(cancellationToken);
        try
        {
            await _mediaRepository.DeleteAsync(_unitOfWork.ClientSession, request.ImageId, cancellationToken);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);
            var resultDeletedImage = await _mediaService.DeleteFileAsync(imageFound.PublicId);
        }
        catch (Exception e)
        {
            await _unitOfWork.AbortTransactionAsync(cancellationToken);
            throw;
        }

        return Result.Success(new Success(MediaMessage.DeleteImageSuccessfully.GetMessage().Message,
            MediaMessage.DeleteImageSuccessfully.GetMessage().Code));
    }
}
