using MongoDB.Bson;

namespace MediaService.Contract.Services.Category;

public record GetAllCategoriesQuery(string? UserId)
  : IQuery<Success<IEnumerable<CategoryResponse>>>;

public record GetCategoryByIdQuery(ObjectId Id) : IQuery<Success<CategoryResponse>>;