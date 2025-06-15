using MediaService.Contract.Enumarations.Post;
using MongoDB.Bson;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetAllPostsFromBookMarkRequestDTO
{
    public string? SearchContent { get; set; }
    public ObjectId? CategoryId { get; set; }
    public string? UserCreatedId { get; set; }
}
