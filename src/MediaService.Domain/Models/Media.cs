using MediaService.Domain.Abstractions.Entities;
using MediaService.Domain.Enums;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Media : DomainEntity<ObjectId>
{

    [BsonElement("public_id")] 
    public string PublicId { get; private set; } = null!;
    [BsonElement("public_url")]
    public string PublicUrl { get; private set; } = null!;
    [BsonElement("type")]
    public MediaType Type { get; private set; }

    public static Media Create(ObjectId id, string publicId, string publicUrl, MediaType type)
    {
        return new Media
        {
            Id = id,
            PublicId = publicId,
            PublicUrl = publicUrl,
            Type = type,
            CreatedDate = DateTime.UtcNow,
            ModifiedDate = DateTime.UtcNow,
            IsDeleted = false
        };
    }
}