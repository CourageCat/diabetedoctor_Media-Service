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
    public PostResponse(string id, string title, string? content, string? contentHtml, string imageUrl, List<string>? references, DateTime createdDate, int view, int like, List<CategoryDTO> categories, UserDTO user, bool isBookMarked, bool isLiked, long wordCount)
    {
        Id = id;
        Title = title;
        Content = content;
        ContentHtml = contentHtml;
        ImageUrl = imageUrl;
        References = references;
        CreatedDate = createdDate;
        View = view;
        Like = like;
        Categories = categories;
        User = user;
        IsBookMarked = isBookMarked;
        IsLiked = isLiked;
        WordCount = wordCount;
    }

    [BsonRepresentation(BsonType.ObjectId)]
    public string Id { get; init; }
    [BsonElement("title")]
    public string Title { get; init; }
    [BsonElement("content")]
    public string? Content { get; init; }
    [BsonElement("content_html")]
    public string? ContentHtml { get; init; }
    [BsonElement("image_url")]
    public string ImageUrl { get; init; }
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
    [BsonElement("user")]
    public UserDTO User { get; init; }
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
    [BsonElement("user")]
    public UserDTO User { get; init; }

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
    [BsonElement("user")]
    public UserDTO User { get; init; }

    [BsonElement("liked_date")]
    public DateTime LikedDate { get; init; }
}


