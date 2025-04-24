using MediaService.Contract.EventBus.Abstractions;
using MediaService.Contract.EventBus.Abstractions.Message;
using MediaService.Contract.EventBus.Events;
using MediaService.Contract.Services.Post;
using MediatR;

namespace MediaService.Application.UseCase.V1.Events;

public class WhenUserCreatedEventHandler : IDomainEventHandler<PostCreatedEvent>
{
    private readonly IEventPublisher _eventPublisher;

    public WhenUserCreatedEventHandler(IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public async Task Handle(PostCreatedEvent postCreatedEvent, CancellationToken cancellationToken)
    {
        var postCreatedIntegrationEvent = new PostCreatedIntegrationEvent
        {
            Id = postCreatedEvent.Id,
            Title = postCreatedEvent.Title,
            ImageUrl = postCreatedEvent.ImageUrl,
            CreatedDate = postCreatedEvent.CreatedDate,
            CategoryId = postCreatedEvent.CategoryId,
            CategoryName = postCreatedEvent.CategoryName,
            CategoryImageUrl = postCreatedEvent.CategoryImageUrl,
            UserId = postCreatedEvent.UserId,
            UserFullName = postCreatedEvent.UserFullName,
            UserImageUrl = postCreatedEvent.UserImageUrl,
        };
        await _eventPublisher.PublishAsync("post.created", postCreatedIntegrationEvent);
    }
}
