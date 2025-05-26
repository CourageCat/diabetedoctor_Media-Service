using MediaService.Contract.Common.Constant.Event;
using MediaService.Contract.EventBus.Abstractions;
using MediaService.Contract.EventBus.Events;
using MediaService.Contract.Services.Post;

namespace MediaService.Application.UseCase.V1.Events;

public class WhenPostUpdateViewEventHandler : IDomainEventHandler<PostUpdateViewEvent>
{
    private readonly IEventPublisher _eventPublisher;

    public WhenPostUpdateViewEventHandler(IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(PostUpdateViewEvent postUpdateViewEvent, CancellationToken cancellationToken)
    {
        var postUpdateViewIntegrationEvent = new PostUpdateViewIntegrationEvent
        {
            PostId = postUpdateViewEvent.Id,
        };
        await _eventPublisher.PublishAsync(MediaConstant.POST_TOPIC, postUpdateViewIntegrationEvent);
    }
}
