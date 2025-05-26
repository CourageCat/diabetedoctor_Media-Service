using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.DTOs.PostDTOs;
public record PostSearchDTO
{
    public PostSearchDTO(string id, string title, string? createdDate, int view, string categoryId, string userId)
    {
        Id = id;
        Title = title;
        CreatedDate = createdDate;
        View = view;
        CategoryId = categoryId;
        UserId = userId;
    }
    public string Id { get; set; }
    public string Title { get; set; }
    public string? CreatedDate { get; set; }
    public int View { get; set; }
    public string CategoryId { get; set; }
    public string UserId { get; set; }

    public void UpdateViewPost()
    {
        View = View + 1;
    }
}
