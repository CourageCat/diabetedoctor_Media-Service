using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.FavouriteCategory;
public sealed class GetAllPostsFromFavouriteCategoryQueryHandler : IQueryHandler<GetAllPostsFromFavouriteCategoryQuery, Success<IEnumerable<FavouriteCategoryResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.FavouriteCategory> DbSet;

    public GetAllPostsFromFavouriteCategoryQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.FavouriteCategory>(typeof(Domain.Models.FavouriteCategory).Name);
    }
    public async Task<Result<Success<IEnumerable<FavouriteCategoryResponse>>>> Handle(GetAllPostsFromFavouriteCategoryQuery request, CancellationToken cancellationToken)
    {
        var result = await GetFavouriteCategoriesWithJoinQueryAsync(request.UserId, cancellationToken);
        return Result.Success(new Success<IEnumerable<FavouriteCategoryResponse>>(FavouriteCategoryMessage.GetAllPostsFromFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.GetAllPostsFromFavouriteCategorySuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<FavouriteCategoryResponse>> GetFavouriteCategoriesWithJoinQueryAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await DbSet.Aggregate()
        .Match(x => x.UserId == userId)
        // Join with Category
        .Lookup(
            foreignCollectionName: "Category",
            localField: "category_id",
            foreignField: "_id",
            @as: "category"
        )
        .Unwind("category", new AggregateUnwindOptions<BsonDocument>
        {
            PreserveNullAndEmptyArrays = true
        })

        // Join Category with Posts
        .Lookup(
            foreignCollectionName: "Post",
            localField: "category._id",
            foreignField: "category_id",
            @as: "posts"
        )

        // Unwind posts temporarily to join with user
        .Unwind("posts", new AggregateUnwindOptions<BsonDocument>
        {
            PreserveNullAndEmptyArrays = true
        })

        // Join Posts with Users
        .Lookup(
            foreignCollectionName: "User",
            localField: "posts.user_id",
            foreignField: "_id",
            @as: "post_user"
        )
        .Unwind("post_user", new AggregateUnwindOptions<BsonDocument>
        {
            PreserveNullAndEmptyArrays = true
        })

        // Take only 3 Posts
        .AppendStage<BsonDocument>(new BsonDocument("$setWindowFields", new BsonDocument
        {
            { "partitionBy", "$category._id" },
            { "sortBy", new BsonDocument("posts.created_date", -1) },
            { "output", new BsonDocument("rowNumber", new BsonDocument("$documentNumber", new BsonDocument())) }
        }))
        .AppendStage<BsonDocument>(new BsonDocument("$match", new BsonDocument("rowNumber", new BsonDocument("$lte", 3))))
        // Merge post with user data
        .AppendStage<BsonDocument>(new BsonDocument("$addFields",
            new BsonDocument("posts.user", "$post_user")
        ))
        .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("category.image_url", "$category.image.public_url")))
        .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("posts.image_url", "$posts.image.public_url")))
        .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("posts.user.user_id._id", "$posts.user.user_id._id")))
        // Sort posts in each Category based on CreatedDate DESC
        .Sort(new BsonDocument("posts.created_date", -1)) // Sort by created_at descending
        // Group posts back under category
        .Group(new BsonDocument
        {
            { "_id", "$category._id" },
            { "favouriteCategoryId", new BsonDocument("$first", "$_id") },
            { "category", new BsonDocument("$first", "$category") },
            { "posts", new BsonDocument("$push", "$posts") }
        })

        // Final reshape
        .Project(new BsonDocument
        {
            { "category._id", 1 },
            { "category.name", 1 },
            { "category.image_url", 1 },
            { "category.created_date", 1 },            
            { "posts._id", 1 },
            { "posts.title", 1 },
            { "posts.image_url", 1 },
            { "posts.created_date", 1 },
            { "posts.view", 1 },
            { "posts.user.user_id._id", 1 },
            { "posts.user.full_name", 1 },
            { "posts.user.public_url", 1 },
        })
        .As<FavouriteCategoryResponse>()
        .ToListAsync(cancellationToken);
        return documents;
    }
}
