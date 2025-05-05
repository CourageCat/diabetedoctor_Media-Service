using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class User : DomainEntity<ObjectId>
{
    public User(ObjectId id, string fullName, string publicUrl, UserId userId)
    {
        Id = id;
        FullName = fullName;
        PublicUrl = publicUrl;
        UserId = userId;
    }

    [BsonElement("full_name")]
    public string FullName { get; }
    [BsonElement("public_url")]
    public string PublicUrl { get; }
    [BsonElement("user_id")]
    public UserId UserId { get; }

    public static User Create(ObjectId id, string fullName, string publicUrl, UserId userId)
    {
        return new User(id, fullName, publicUrl, userId);
    }
}