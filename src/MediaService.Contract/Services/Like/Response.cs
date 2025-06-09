using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Contract.Services.Like;
[BsonIgnoreExtraElements]
public record PostLikeResponse
{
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
    [BsonElement("like")]
    public int Like { get; init; }
    [BsonElement("is_bookmarked")]
    public bool IsBookMarked { get; init; }
    [BsonElement("word_count")]
    public long WordCount { get; init; }
    [BsonElement("category")]
    public CategoryDTO Category { get; init; }
    [BsonElement("user")]
    public UserDTO User { get; init; }

    [BsonElement("liked_date")]
    public DateTime BookMarkedDate { get; init; }
}
