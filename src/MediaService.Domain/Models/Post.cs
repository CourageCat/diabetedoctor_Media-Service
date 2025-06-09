using MediaService.Contract.Enumarations.Post;
using MediaService.Domain.Abstractions.Entities;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Post : DomainEntity<ObjectId>
{
    [BsonElement("title")]
    public string Title { get; private set; } = default!;
    [BsonElement("title_normalize")]
    public string TitleNormalize { get; private set; } = default!;
    [BsonElement("content")]
    public string Content { get; private set; } = default!;
    [BsonElement("content_html")]
    public string ContentHtml { get; private set; } = default!;
    [BsonElement("view")]
    public int View { get; private set; } = default!;
    [BsonElement("like")]
    public int Like { get; private set; } = default!;
    [BsonElement("status")]
    public Status Status { get; private set; } = default!;
    [BsonElement("image")]
    public Image Image { get; private set; } = default!;
    [BsonElement("references")]
    public List<string> References {  get; private set; }
    [BsonElement("user_id")]
    public UserId UserId { get; private set; }

    public static Post Create(ObjectId id, string title, string titleNormalize, string content, string contentHtml, Status status, Image image, List<string>? references, UserId userId)
    {
        return new Post
        {
            Id = id,
            Title = title,
            TitleNormalize = titleNormalize,
            Content = content,
            ContentHtml = contentHtml,
            View = 0,
            Like = 0,
            Status = status,
            Image = image,
            References = references ?? [],
            UserId = userId,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = false,
        };       
    }
    public void UpdateViewPost()
    {
        View = View + 1;
    }
    public void UpdateLikePost(bool isLike)
    {
        if (isLike)
        {
            Like = Like + 1;
        }
        else
        {
            Like = Like - 1;
        }
    }
}
