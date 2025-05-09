using MediaService.Contract.Services.Category;

using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Category;

public sealed class GetAllCategoriesQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllCategoriesQuery, Success<IEnumerable<CategoryResponse>>>
{
    public async Task<Result<Success<IEnumerable<CategoryResponse>>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var result = await GetCategoriesAsync(cancellationToken);

        return Result.Success(new Success<IEnumerable<CategoryResponse>>(CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code, CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        var documents = await context.Categories.Aggregate()
            .AppendStage<CategoryResponse>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .Sort(Builders<CategoryResponse>.Sort.Descending(c => c.CreatedDate))
            // Select fields
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "name", 1 },
                { "image_url", 1 },
                { "created_date", 1 },
                { "is_added_to_favourite", 1 }
            })
            .As<CategoryResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
