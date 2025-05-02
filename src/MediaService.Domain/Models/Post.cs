using MediaService.Domain.Abstractions.Entities;
using MediaService.Domain.ValueObjects;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Post : DomainEntity<ObjectId>
{
    [BsonElement("title"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string Title { get; private set; } = default!;
    [BsonElement("title_normalize"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string TitleNormalize { get; private set; } = default!;
    [BsonElement("content"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string Content { get; private set; } = default!;
    [BsonElement("content_html"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string ContentHtml { get; private set; } = default!;
    [BsonElement("image")]
    public Image Image { get; private set; } = default!;
    [BsonElement("references")]
    public List<string> References {  get; private set; }
    [BsonElement("category_id"), BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public ObjectId CategoryId { get; private set; }
    [BsonElement("user_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string UserId { get; private set; }

    public static Post Create(ObjectId id, string title, string titleNormalize, string content, string contentHtml, Image image, List<string>? references, ObjectId categoryId, string userId)
    {
        var post =  new Post
        {
            Id = id,
            Title = title,
            TitleNormalize = titleNormalize,
            Content = content,
            ContentHtml = contentHtml,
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
}
