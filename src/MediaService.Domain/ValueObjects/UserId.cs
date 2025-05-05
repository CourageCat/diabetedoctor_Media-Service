using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.ValueObjects;
public record UserId
{
    public UserId(string id)
    {
        Id = id;
    }

    [BsonElement("_id")]
    public string Id { get; }

    public static UserId Of(string id)
    {
        return new UserId(id);
    }
}
