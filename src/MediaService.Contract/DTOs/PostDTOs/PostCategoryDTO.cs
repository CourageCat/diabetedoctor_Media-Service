using MongoDB.Bson.Serialization.Attributes;
using MongoDB.Bson;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.UserDTOs;

namespace MediaService.Contract.DTOs.PostDTOs;
[BsonIgnoreExtraElements]
public record PostCategoryDTO
{
    public PostCategoryDTO(CategoryDTO category)
    {
        Category = category;
    }
    [BsonElement("category")]
    public CategoryDTO Category { get; init; }
}
