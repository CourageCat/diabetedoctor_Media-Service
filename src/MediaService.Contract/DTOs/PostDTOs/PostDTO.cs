using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;

namespace MediaService.Contract.DTOs.PostDTOs;
[BsonIgnoreExtraElements]
public record PostDTO
{
    public PostDTO(string id, string title, string imageUrl, DateTime createdDate, CategoryDTO category, UserDTO user)
    {
        Id = id;
        Title = title;
        ImageUrl = imageUrl;
        CreatedDate = createdDate;
        Category = category;
        User = user;
    }

    [BsonRepresentation(BsonType.ObjectId)]
    [BsonElement("_id")]
    public string Id { get; init; }
    [BsonElement("title")]
    public string Title { get; init; }
    [BsonElement("image_url")]
    public string ImageUrl { get; init; }
    [BsonElement("created_date")]
    public DateTime CreatedDate { get; init; }
    [BsonElement("view")]
    public int View { get; init; }
    [BsonElement("category")]
    public CategoryDTO Category { get; init; }
    [BsonElement("user")]
    public UserDTO User { get; init; }
}
