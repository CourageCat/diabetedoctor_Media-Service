using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetAllPostsRequestDTO
{
    public string? Title { get; set; }
    public string? Content { get; set; }
    public string? CategoryId { get; set; }
    public string? UserCreatedId { get; set; }
}
