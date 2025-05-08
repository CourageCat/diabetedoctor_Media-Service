using MediaService.Contract.DTOs.PostDTOs;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;

namespace MediaService.Contract.Services.BookMark;
[BsonIgnoreExtraElements]
public record BookMarkResponse
{
    [BsonElement("created_date")]
    public DateTime CreatedDate { get; init; }
    [BsonElement("post")]
    public PostDTO Post { get; init; }

    public BookMarkResponse(DateTime createdDate, PostDTO post)
    {
        CreatedDate = createdDate;
        Post = post;
    }
}
