namespace MediaService.Contract.Services.Category;

public record GetAllCategoriesQuery()
  : IQuery<Success<IEnumerable<CategoryResponse>>>;

public record GetCategoryByIdQuery(string Id) : IQuery<Success<CategoryResponse>>;

public record GetAllCategoriesByUserQuery(string UserId)
  : IQuery<Success<IEnumerable<CategoryResponse>>>;