using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.DTOs.PostDTOs;
[BsonIgnoreExtraElements]
public record PostSearchDTO
{
    public PostSearchDTO(string id, string title, DateTime? createdDate, string categoryId, string userId)
    {
        Id = id;
        Title = title;
        CreatedDate = createdDate;
        CategoryId = categoryId;
        UserId = userId;
    }
    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("_id")]
    [Keyword(Name = "id")]
    [JsonInclude]
    public string Id { get; init; }
    [BsonElement("title")]
    [Keyword(Name = "title")]
    [JsonInclude]
    public string Title { get; init; }
    [BsonElement("created_date")]
    public DateTime? CreatedDate { get; init; }
    [BsonElement("view")]
    public int View { get; init; }
    [BsonElement("category")]
    [Keyword(Name = "category")]
    [JsonInclude]
    public string CategoryId { get; init; }
    [BsonElement("user")]
    [Keyword(Name = "user")]
    [JsonInclude]
    public string UserId { get; init; }
}
