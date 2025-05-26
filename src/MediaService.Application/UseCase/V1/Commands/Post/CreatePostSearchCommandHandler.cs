using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MediatR;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class CreatePostSearchCommandHandler : ICommandHandler<CreatePostSearchCommand>
{
    private readonly ISearchEngineService<PostSearchDTO> _searchEngineService;

    public CreatePostSearchCommandHandler(ISearchEngineService<PostSearchDTO> searchEngineService)
    {        
        _searchEngineService = searchEngineService;        
    }

    public async Task<Result> Handle(CreatePostSearchCommand request, CancellationToken cancellationToken)
    {
        var createdDate = request.CreatedDate.HasValue ? request.CreatedDate.Value.ToString("o") : "";
        var postSearchAdded = new PostSearchDTO(request.Id, request.Title, createdDate, request.View, request.CategoryId, request.UserId);
        await _searchEngineService.CreateVietnameseSettingIfNotExistsAsync(cancellationToken);
        //await _searchEngineService.CreateIndexIfNotExistsAsync(nameof(PostSearchDTO), cancellationToken);
        await _searchEngineService.AddOrUpdate(postSearchAdded, cancellationToken);
        return Result.Success(new Success("", ""));
    }
}
