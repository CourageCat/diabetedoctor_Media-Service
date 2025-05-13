using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class User : DomainEntity<ObjectId>
{

    [BsonElement("full_name")]
    public string FullName { get; private set; }
    [BsonElement("avatar")]
    public Image Avatar { get; private set; }
    [BsonElement("user_id")]
    public UserId UserId { get; private set; }

    public static User Create(ObjectId id, string fullName, Image avatar, UserId userId)
    {
        return new User
        {
            Id = id,
            FullName = fullName,
            Avatar = avatar,
            UserId = userId,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            IsDeleted = false
        };
    }
}