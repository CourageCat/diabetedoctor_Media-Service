using MediaService.Contract.DTOs.MediaDTOs;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using Nest;
using System.Text.Json.Serialization;

namespace MediaService.Contract.DTOs.UserDTOs;

[BsonIgnoreExtraElements]
public record UserDTO
{
    public UserDTO(string id, string fullName, string imageUrl)
    {
        Id = id;
        FullName = fullName;
        ImageUrl = imageUrl;
    }

    [BsonElement("_id")]
    [Keyword(Name = "id")]
    [JsonInclude]
    public string Id { get; init; }
    [BsonElement("full_name")]
    [Keyword(Name = "full_name")]
    [JsonInclude]
    public string FullName { get; init; }
    [BsonElement("public_url")]
    [Keyword(Name = "public_url")]
    [JsonInclude]
    public string ImageUrl { get; init; }
}

