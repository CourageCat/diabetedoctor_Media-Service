namespace MediaService.Contract.EventBus.Events.UserIntegrationEvents;

public record UserCreatedIntegrationEvent : IntegrationEvent
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string Avatar { get; set; }
}
