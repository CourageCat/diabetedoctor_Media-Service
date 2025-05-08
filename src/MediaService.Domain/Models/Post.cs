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
    [BsonElement("image")]
    public Image Image { get; private set; } = default!;
    [BsonElement("references")]
    public List<string> References {  get; private set; }
    [BsonElement("category_id"), BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public ObjectId CategoryId { get; private set; }
    [BsonElement("user_id")]
    public ObjectId UserId { get; private set; }

    public static Post Create(ObjectId id, string title, string titleNormalize, string content, string contentHtml, Image image, List<string>? references, ObjectId categoryId, ObjectId userId)
    {
        var post =  new Post
        {
            Id = id,
            Title = title,
            TitleNormalize = titleNormalize,
            Content = content,
            ContentHtml = contentHtml,
            View = 0,
            Image = image,
            CategoryId = categoryId,
            UserId = userId,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            IsDeleted = false,
        };
        if(references != null )
        {
            post.References = references;
        }
        return post;
    }
    public void UpdateViewPost()
    {
        View = View + 1;
    }
}
