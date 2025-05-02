using static MediaService.Contract.DTOs.PostDTOs.PostResponseDTO;

namespace MediaService.Contract.Services.Post;
public record PostResponse(string Id, string Title, string? Content, string? ContentHtml, string ImageUrl, List<string>? References, DateTime CreatedDate, CategoryDTO Category, UserDTO User, bool IsBookMarked);
