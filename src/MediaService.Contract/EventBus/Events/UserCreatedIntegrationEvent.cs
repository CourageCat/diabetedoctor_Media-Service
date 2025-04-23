namespace MediaService.Contract.EventBus.Events;

public class UserCreatedIntegrationEvent : IntegrationEvent
{
    public string Id { get; set; }
    public string FullName { get; set; }
    public string ImageUrl { get; set; }
}
