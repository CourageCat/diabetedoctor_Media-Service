using MediaService.Domain.Abstractions.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class FavouriteCategory : DomainEntity<ObjectId>
{
    [BsonElement("category_id"), BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
    public ObjectId CategoryId { get; private set; }
    [BsonElement("user_id"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string UserId { get; private set; }
}
