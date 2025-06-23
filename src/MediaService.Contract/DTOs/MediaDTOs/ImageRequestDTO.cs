using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Contract.DTOs.MediaDTOs;

public class ImageRequestDTO
{
    public ImageRequestDTO(string key, IFormFile image)
    {
        Key = key;
        Image = image;
    }

    [BsonElement("key")]
    public string Key { get; init; }
    [BsonElement("image")]
    public IFormFile Image { get; init; }
}
