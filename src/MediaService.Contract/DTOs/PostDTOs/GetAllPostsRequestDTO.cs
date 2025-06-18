using MediaService.Contract.Enumarations.Post;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace MediaService.Contract.DTOs.PostDTOs;
public record GetAllPostsRequestDTO
{
    public string? SearchContent { get; set; }
    public ObjectId[]? CategoryIds { get; set; } = default!;
    public string? ModeratorId { get; set; }
    public string? DoctorId { get; set; }
}
