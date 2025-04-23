using MediaService.Contract.Services.Category;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Data.Entity;
using MediaService.Contract.Services.Post;

namespace MediaService.Application.UseCase.V1.Queries.Category;
public sealed class GetAllCategoriesByUserQueryHandler : IQueryHandler<GetAllCategoriesByUserQuery, Success<IEnumerable<CategoryResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Category> CategoryDbSet;
    private readonly IMongoCollection<Domain.Models.User> UserDbSet;

    public GetAllCategoriesByUserQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        CategoryDbSet = Database.GetCollection<Domain.Models.Category>(typeof(Domain.Models.Category).Name);
        UserDbSet = Database.GetCollection<Domain.Models.User>(typeof(Domain.Models.User).Name);
    }
    public async Task<Result<Success<IEnumerable<CategoryResponse>>>> Handle(GetAllCategoriesByUserQuery request, CancellationToken cancellationToken)
    {
        // Check User existed
        //var userFound = await UserDbSet.Find(x => x.Id == request.UserId).FirstOrDefaultAsync(cancellationToken) ?? throw new UserException.UserNotFoundException();
        // Find all Categories with join query
        var categoriesFound = await GetAllCategoriesWithJoinAsync(request.UserId, cancellationToken);
        var result = MapListBsonDocumentsToListCategoryResponses(categoriesFound);
        return Result.Success(new Success<IEnumerable<CategoryResponse>>(CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code, CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<BsonDocument>> GetAllCategoriesWithJoinAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await CategoryDbSet.Aggregate()
            // Filter
            .Match(x => true)
            // Check if User has Add Category To Favourite or not
            .AppendStage<BsonDocument>(new BsonDocument("$lookup", new BsonDocument
            {
                { "from", "FavouriteCategory" },
                { "let", new BsonDocument
                    {
                    { "categoryId", "$_id" },
                        { "userId", userId }
                    }
                },
                { "pipeline", new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("$expr",
                            new BsonDocument("$and", new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$category_id", "$$categoryId" }),
                                new BsonDocument("$eq", new BsonArray { "$user_id", "$$userId" })
                            })
                        ))
                    }
                },
                { "as", "favouriteCategory" }
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("is_added_to_favourite",
                    new BsonDocument("$gt", new BsonArray
                        { new BsonDocument("$size", "$favouriteCategory"),0 }
                    )
                )
            ))
            // Select fields
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "name", 1 },
                { "image", 1 },
                { "created_date", 1 },
                { "is_added_to_favourite", 1 }
            })
            .ToListAsync(cancellationToken);
        return documents;
    }

    public IEnumerable<CategoryResponse> MapListBsonDocumentsToListCategoryResponses(IEnumerable<BsonDocument> documents)
    {
        var categoryResponses = documents.Select(category => new CategoryResponse(
            category["_id"].AsObjectId.ToString(),
            category["name"].AsString,
            null,
            category["image"]["public_url"].AsString,
            category["created_date"].ToUniversalTime(),
            category["is_added_to_favourite"].AsBoolean
        )).ToList();
        return categoryResponses;
    }
}
