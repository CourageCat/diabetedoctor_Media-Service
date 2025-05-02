using static MediaService.Contract.DTOs.PostDTOs.PostEventDTO;

namespace MediaService.Contract.Services.Post;
public record CreatePostCommand(string Title, string Content, string ContentHtml, IFormFile Image, List<string>? References, string CategoryId, string UserId) : ICommand;

public record NotiPostCreatedCommand(string Id, string Title, string ImageUrl, DateTime CreatedDate, CategoryDTO Category, UserDTO User) : ICommand;
