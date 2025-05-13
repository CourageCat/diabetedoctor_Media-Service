using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.Text.Json.Serialization;
using static MediaService.Contract.DTOs.PostDTOs.PostDTO;

namespace MediaService.Contract.Services.Post;

[BsonIgnoreExtraElements]
public record PostResponse
{
    public PostResponse(string id, string title, string? content, string? contentHtml, string imageUrl, List<string>? references, DateTime createdDate, int view, CategoryDTO category, UserDTO user, bool isBookMarked, long wordCount)
    {
        Id = id;
        Title = title;
        Content = content;
        ContentHtml = contentHtml;
        ImageUrl = imageUrl;
        References = references;
        CreatedDate = createdDate;
        View = view;
        Category = category;
        User = user;
        IsBookMarked = isBookMarked;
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
    [BsonElement("category")]
    public CategoryDTO Category { get; init; }
    [BsonElement("user")]
    public UserDTO User { get; init; }
    [BsonElement("is_bookmarked")]
    public bool IsBookMarked { get; init; }
    [BsonElement("word_count")]
    public long WordCount { get; init; }
}


