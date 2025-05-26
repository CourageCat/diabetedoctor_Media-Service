namespace MediaService.Contract.Services.Post;

public record PostCreatedEvent(string Id, string Title, string ImageUrl, DateTime? CreatedDate, int View, string CategoryId, string UserId) : IDomainEvent;
public record PostUpdateViewEvent(string Id) : IDomainEvent;

