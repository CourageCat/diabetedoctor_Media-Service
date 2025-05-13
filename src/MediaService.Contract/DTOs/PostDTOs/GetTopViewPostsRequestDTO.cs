using MediaService.Contract.Enumarations.Post;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetTopViewPostsRequestDTO
{
    public int NumberOfPosts { get; set; }
    public int NumberOfDays { get; set; }
}
