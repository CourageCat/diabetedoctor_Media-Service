using MediaService.Contract.Services.Category;
using MediaService.Persistence;
using MongoDB.Bson;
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
        var result = await GetCategoriesAsync(cancellationToken);

        return Result.Success(new Success<IEnumerable<CategoryResponse>>(CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code, CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<CategoryResponse>> GetCategoriesAsync(CancellationToken cancellationToken)
    {
        var documents = await DbSet.Aggregate()
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$sort", new BsonDocument("created_date", -1)))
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
