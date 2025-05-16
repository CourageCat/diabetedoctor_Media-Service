using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.DTOs.CategoryDTOs;
[BsonIgnoreExtraElements]
public record CategoryDTO
{
    public CategoryDTO(string id, string name, string imageUrl)
    {
        Id = id;
        Name = name;
        ImageUrl = imageUrl;
    }

    [BsonRepresentation(BsonType.ObjectId)]
    [Keyword(Name = "id")]
    [JsonInclude]
    public string Id { get; init; }
    [BsonElement("name")]
    [Keyword(Name = "name")]
    [JsonInclude]
    public string Name { get; init; }
    [BsonElement("image_url")]
    [Keyword(Name = "image_url")]
    [JsonInclude]
    public string ImageUrl { get; init; }
}
