using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Contract.Services.Media;
public record MediaResponse
{
    [BsonElement("public_id")]
    public string PublicId { get; init; }
    [BsonElement("public_url")]
    public string PublicUrl { get; init; }

    public MediaResponse(string publicId, string publicUrl)
    {
        PublicId = publicId;
        PublicUrl = publicUrl;
    }
}
