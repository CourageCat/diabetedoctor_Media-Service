using MediaService.Contract.EventBus.Abstractions.Message;

namespace MediaService.Contract.EventBus.Events.TodoIntegrationEvents;

public class TodoExampleIntegrationEvent : IntegrationEvent
{
    public Guid Id { get; set; }
    public string Example { get; set; } = default!;
}