using LinqKit;
using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Category;

public sealed class GetAllCategoriesQueryHandler : IQueryHandler<GetAllCategoriesQuery, Success<IEnumerable<CategoryResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Category> DbSet;

    public GetAllCategoriesQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Category>(typeof(Domain.Models.Category).Name);
    }

    public async Task<Result<Success<IEnumerable<CategoryResponse>>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        // Find All Categories
        var categories = await DbSet
        .Find(Builders<Domain.Models.Category>.Filter.Empty)
        .Project<Domain.Models.Category>(Builders<Domain.Models.Category>.Projection
        .Include(c => c.Id)
        .Include(c => c.Name)
        .Include(c => c.Image)
        .Include(c => c.CreatedDate))
        .ToListAsync(cancellationToken);

        // Sorting result (DESC in CreatedDate)
        var categorySorted = categories.OrderByDescending(x => x.CreatedDate);
        // Mapping List Categories Model to List Categories Response
        var result = MapListCategoryToListCategoryResponse(categories);
        // Return Result
        return Result.Success(new Success<IEnumerable<CategoryResponse>>(CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code, CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }

    public IEnumerable<CategoryResponse> MapListCategoryToListCategoryResponse(IEnumerable<Domain.Models.Category> categories)
    {
        var categoriesResponse = new List<CategoryResponse>();
        categories.ForEach(c =>
        {
            categoriesResponse.Add(new CategoryResponse(c.Id.ToString(), c.Name, c.Description, c.Image.PublicUrl, c.CreatedDate.Value, false));
        });
        return categoriesResponse;
    }
}
