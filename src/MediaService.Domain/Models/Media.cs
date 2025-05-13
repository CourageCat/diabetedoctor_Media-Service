using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Media : DomainEntity<ObjectId>
{

    [BsonElement("public_id")]
    public string PublicId { get; private set; }
    [BsonElement("public_url")]
    public string PublicUrl { get; private set; }

    public static Media Create(ObjectId id, string publicId, string publicUrl)
    {
        return new Media
        {
            Id = id,
            PublicId = publicId,
            PublicUrl = publicUrl,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            IsDeleted = false
        };
    }
}