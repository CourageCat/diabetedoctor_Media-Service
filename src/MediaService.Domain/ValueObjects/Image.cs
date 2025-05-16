using MongoDB.Bson.Serialization.Attributes;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Domain.ValueObjects;

public record Image
{
    public Image(string publicId, string publicUrl)
    {
        PublicId = publicId;
        PublicUrl = publicUrl;
    }
    [BsonElement("public_id")]
    public string PublicId { get; }
    [BsonElement("public_url")]
    public string PublicUrl { get; }

    public static Image Of(string publicId, string publicUrl)
    {
        return new Image(publicId, publicUrl);
    }
}