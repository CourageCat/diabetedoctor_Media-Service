using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.ValueObjects;
using MediatR;
using MongoDB.Bson;

namespace MediaService.Application.UseCase.V1.Commands.Post;
public sealed class UpdateViewPostCommandHandler : ICommandHandler<UpdateViewPostCommand>
{
    private readonly ISearchEngineService<PostSearchDTO> _searchEngineService;

    public UpdateViewPostCommandHandler(ISearchEngineService<PostSearchDTO> searchEngineService)
    {
        _searchEngineService = searchEngineService;
    }

    public async Task<Result> Handle(UpdateViewPostCommand request, CancellationToken cancellationToken)
    {
        var postFound = await _searchEngineService.Get(request.Id, cancellationToken) ?? throw new PostException.PostNotFoundException();
        postFound.UpdateViewPost();
        await _searchEngineService.AddOrUpdate(postFound, cancellationToken);
        return Result.Success(new Success("", ""));
    }
}
