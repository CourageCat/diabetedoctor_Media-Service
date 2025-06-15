using MediaService.Contract.Enumarations.Post;
using MongoDB.Bson;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetAllPostsRequestDTO
{
    public string? SearchContent { get; set; }
    public ObjectId? CategoryId { get; set; }
    public string? ModeratorId { get; set; }
    public string? DoctorId { get; set; }
}
