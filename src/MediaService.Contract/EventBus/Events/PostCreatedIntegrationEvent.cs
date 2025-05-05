using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Contract.EventBus.Events;

public class PostCreatedIntegrationEvent : IntegrationEvent
{
    public string PostId { get; set; }
    public string Title { get; set; }
    public string Thumbnail { get; set; }
}
