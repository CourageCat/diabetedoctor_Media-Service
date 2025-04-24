using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Contract.EventBus.Events;

public class PostCreatedIntegrationEvent : IntegrationEvent
{
    public string Id { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string CategoryImageUrl {  get; set; }
    public string UserId { get; set; }
    public string UserFullName { get; set; }
    public string UserImageUrl { get; set; }
}
