using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Category;

public sealed class GetCategoryByIdQueryHandler : IQueryHandler<GetCategoryByIdQuery, Success<CategoryResponse>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Category> DbSet;
    public GetCategoryByIdQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Category>(typeof(Domain.Models.Category).Name);
    }

    public async Task<Result<Success<CategoryResponse>>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        // Check Category existed
        var objectId = ObjectId.Parse(request.Id);
        var categoryFound = await DbSet.Find(Builders<Domain.Models.Category>.Filter.Eq(c => c.Id, objectId)).FirstOrDefaultAsync(cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        // Map Category Model to Category Response
        var result = MapCategoryToCategoryResponse(categoryFound);
        // Return Result
        return Result.Success(new Success<CategoryResponse>(CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Code, CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Message, result));
    }

    public CategoryResponse MapCategoryToCategoryResponse(Domain.Models.Category category)
    {
        var categoryResponse = new CategoryResponse(category.Id.ToString(), category.Name, category.Description, category.Image.PublicUrl, category.CreatedDate.Value, false);
        return categoryResponse;
    }
}
