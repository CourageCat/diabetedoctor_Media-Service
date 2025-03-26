using MediaService.Contract.EventBus.Abstractions.Message;

namespace MediaService.Contract.EventBus.Abstractions;

public interface IEventPublisher
{
    Task PublishAsync<TEvent>(string? topic, TEvent @event) where TEvent: IntegrationEvent;
}