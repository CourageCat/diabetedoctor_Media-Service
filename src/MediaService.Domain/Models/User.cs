using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class User
{
    public User(string id, string fullName, string publicUrl)
    {
        Id = id;
        FullName = fullName;
        PublicUrl = publicUrl;
    }

    [BsonElement("_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string Id { get; }

    [BsonElement("full_name"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string FullName { get; }
    [BsonElement("public_url"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string PublicUrl { get; }

    public static User Create(string id, string fullName, string publicUrl)
    {
        return new User(id, fullName, publicUrl);
    }
}