using MediaService.Domain.Abstractions.Entities;
using MediaService.Domain.Enums;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Domain.Models;

public class Category : DomainEntity<ObjectId>
{
    [BsonElement("name"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string Name { get; private set; } = default!;
    [BsonElement("description"), BsonRepresentation(MongoDB.Bson.BsonType.String)]
    public string Description { get; private set; } = default!;
    [BsonElement("image")]
    public ValueObjects.Image Image { get; private set; } = default!;
    public static Category Create(string name, string description, Image image)
    {
        return new Category
        {
            Name = name,
            Description = description,
            Image = image,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            IsDeleted = false
        };
    }

    public static Category Create(ObjectId id, string name, string description, Image image)
    {
        return new Category
        {
            Id = id,
            Name = name,
            Description = description,
            Image = image,
            CreatedDate = DateTime.Now,
            ModifiedDate = DateTime.Now,
            IsDeleted = false
        };
    }

    public void Update(string name, string description, Image image)
    {
        Name = name;
        Description = description;
        Image = image;
        ModifiedDate = DateTime.Now;
    }
}