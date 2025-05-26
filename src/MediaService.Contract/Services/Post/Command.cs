namespace MediaService.Contract.Services.Post;
public record CreatePostCommand(string Title, string Content, string ContentHtml, IFormFile Image, List<string>? References, string CategoryId, string UserId) : ICommand;

public record CreatePostSearchCommand(string Id, string Title, DateTime? CreatedDate, int View, string CategoryId, string UserId) : ICommand;

public record UpdateViewPostCommand(string Id) : ICommand;
