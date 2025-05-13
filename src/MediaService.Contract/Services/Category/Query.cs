namespace MediaService.Contract.Services.Category;

public record GetAllCategoriesQuery(string? UserId)
  : IQuery<Success<IEnumerable<CategoryResponse>>>;

public record GetCategoryByIdQuery(string Id) : IQuery<Success<CategoryResponse>>;