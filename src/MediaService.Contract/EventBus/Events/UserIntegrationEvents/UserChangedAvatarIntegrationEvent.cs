namespace MediaService.Contract.EventBus.Events.UserIntegrationEvents;

public record UserChangedAvatarIntegrationEvent : IntegrationEvent
{
    public string UserId { get; init; } = null!;
    public string Avatar { get; init; } = null!;
}