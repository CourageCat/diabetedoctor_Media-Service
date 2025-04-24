using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Contract.Services.Post;

public record PostCreatedEvent(string Id, string Title, string ImageUrl, DateTime? CreatedDate, string CategoryId, string CategoryName, string CategoryImageUrl, string UserId, string UserFullName, string UserImageUrl) : IDomainEvent;
