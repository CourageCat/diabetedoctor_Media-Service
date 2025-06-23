using MediaService.Contract.Enumarations.Media;
using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Media : DomainEntity<ObjectId>
{

    [BsonElement("public_id")]
    public string PublicId { get; private set; }
    [BsonElement("public_url")]
    public string PublicUrl { get; private set; }
    [BsonElement("type")]
    public Contract.Enumarations.Media.Type Type { get; private set; }

    public static Media Create(ObjectId id, string publicId, string publicUrl, Contract.Enumarations.Media.Type type)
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