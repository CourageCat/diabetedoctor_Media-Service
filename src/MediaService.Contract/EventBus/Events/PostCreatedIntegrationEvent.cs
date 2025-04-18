using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Contract.EventBus.Events;

public class PostCreatedIntegrationEvent : IntegrationEvent
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public DateTime CreatedDate { get; set; }
    public CategoryDTO Category { get; set; }
    public UserDTO User { get; set; }
}
