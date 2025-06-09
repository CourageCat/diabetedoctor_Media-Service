using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetAllPostsFromBookMarkRequestDTO
{
    public string? SearchContent { get; set; }
    public string? CategoryId { get; set; }
    public string? UserCreatedId { get; set; }
}
