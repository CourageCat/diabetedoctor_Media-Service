using Elastic.Clients.Elasticsearch.Requests;
using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events;
using MediaService.Contract.Services.Post;
using MediaService.Contract.Services.User;
using MediatR;
using Microsoft.Extensions.Logging;
using Nest;

namespace MediaService.Application.UseCase.V1.IntegrationEvents;

public class PostIntegrationEventHandler
    (ISender sender, ILogger<PostIntegrationEventHandler> logger)
    : IIntegrationEventHandler<PostCreatedIntegrationEvent>, IIntegrationEventHandler<PostUpdateViewIntegrationEvent>
{
    public async Task Handle(PostCreatedIntegrationEvent request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Subcribing event {nameof(PostCreatedIntegrationEvent)}");
        await sender.Send(new CreatePostSearchCommand(request.PostId, request.Title, request.CreatedDate, request.View, request.CategoryId, request.UserId), cancellationToken);
    }

    public async Task Handle(PostUpdateViewIntegrationEvent request, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Subcribing event {nameof(PostUpdateViewEvent)}");
        await sender.Send(new UpdateViewPostCommand(request.PostId), cancellationToken);
    }
}
