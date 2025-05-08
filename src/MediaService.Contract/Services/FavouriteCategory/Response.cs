using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace MediaService.Contract.Services.FavouriteCategory;
[BsonIgnoreExtraElements]
public record FavouriteCategoryResponse
{
    [BsonElement("category")]
    public CategoryDTO Category { get; init; }
    [BsonElement("posts")]
    public List<PostDTO> Posts { get; init; }

    public FavouriteCategoryResponse(CategoryDTO category, List<PostDTO> posts)
    {
        Category = category;
        Posts = posts;
    }
}
