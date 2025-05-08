using MediaService.Contract.Services.Category;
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
        var result = await GetCategorieAsync(request.Id, cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        return Result.Success(new Success<CategoryResponse>(CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Code, CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Message, result));
    }

    public async Task<CategoryResponse> GetCategorieAsync(string id, CancellationToken cancellationToken)
    {
        var documents = await DbSet.Aggregate()
            .Match(c => c.Id == ObjectId.Parse(id))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$sort", new BsonDocument("created_date", -1)))
            // Select fields
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "name", 1 },
                { "description", 1 },
                { "image_url", 1 },
                { "created_date", 1 },
                { "is_added_to_favourite", 1 }
            })
            .As<CategoryResponse>()
            .FirstOrDefaultAsync(cancellationToken);
        return documents;
    }
}
