using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.DTOs.PostDTOs;
public record PostSearchDTO
{
    public PostSearchDTO(string id, string title, DateTime? createdDate, int view, string categoryId, string userId)
    {
        Id = id;
        Title = title;
        CreatedDate = createdDate;
        View = view;
        CategoryId = categoryId;
        UserId = userId;
    }
    public string Id { get; init; }
    public string Title { get; init; }
    public DateTime? CreatedDate { get; init; }
    public int View { get; init; }
    public string CategoryId { get; init; }
    public string UserId { get; init; }
}
