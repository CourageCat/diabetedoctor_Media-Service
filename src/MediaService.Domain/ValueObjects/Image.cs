using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.ValueObjects;

public record Image
{
    public Image(string publicId, string publicUrl)
    {
        PublicId = publicId;
        PublicUrl = publicUrl;
    }

    [BsonElement("public_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string PublicId { get; }
    [BsonElement("public_url"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string PublicUrl { get; }

    public static Image Of(string publicId, string publicUrl)
    {
        return new Image(publicId, publicUrl);
    }
}