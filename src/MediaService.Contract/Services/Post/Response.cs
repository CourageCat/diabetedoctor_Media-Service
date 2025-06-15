using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using static MediaService.Contract.DTOs.PostDTOs.PostDTO;

namespace MediaService.Contract.Services.Post;

[BsonIgnoreExtraElements]
public record PostResponse
{
    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; init; }
    [BsonElement("title")]
    public string Title { get; init; }
    [BsonElement("content")]
    public string? Content { get; init; }
    [BsonElement("content_html")]
    public string? ContentHtml { get; init; }
    [BsonElement("thumbnail")]
    public string Thumbnail { get; init; }
    [BsonElement("references")]
    public List<string>? References { get; init; }
    [BsonElement("created_date")]
    public DateTime CreatedDate { get; init; }
    [BsonElement("view")]
    public int View { get; init; }
    [BsonElement("like")]
    public int Like { get; init; }
    [BsonElement("categories")]
    public List<CategoryDTO> Categories { get; init; }
    [BsonElement("moderator")]
    public UserDTO Moderator { get; init; }
    [BsonElement("doctor")]
    public UserDTO Doctor { get; init; }
    [BsonElement("is_bookmarked")]
    public bool IsBookMarked { get; init; }
    [BsonElement("is_liked")]
    public bool IsLiked { get; init; }
    [BsonElement("word_count")]
    public long WordCount { get; init; }
}

[BsonIgnoreExtraElements]
public record PostFromBookMarkResponse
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
    [BsonElement("is_liked")]
    public bool IsLiked { get; init; }
    [BsonElement("word_count")]
    public long WordCount { get; init; }
    [BsonElement("categories")]
    public List<CategoryDTO> Categories { get; init; }
    [BsonElement("moderator")]
    public UserDTO Moderator { get; init; }
    [BsonElement("doctor")]
    public UserDTO Doctor { get; init; }

    [BsonElement("bookmarked_date")]
    public DateTime BookmarkedDate { get; init; }
}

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
    [BsonElement("categories")]
    public List<CategoryDTO> Categories { get; init; }
    [BsonElement("moderator")]
    public UserDTO Moderator { get; init; }
    [BsonElement("doctor")]
    public UserDTO Doctor { get; init; }

    [BsonElement("liked_date")]
    public DateTime LikedDate { get; init; }
}


