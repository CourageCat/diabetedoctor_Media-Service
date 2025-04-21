using LinqKit;
using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Linq;
using static MediaService.Contract.DTOs.FavouriteCategoryDTOs.FavouriteCategoryResponseDTO;

namespace MediaService.Application.UseCase.V1.Queries.FavouriteCategory;
public sealed class GetAllPostsFromFavouriteCategoryQueryHandler : IQueryHandler<GetAllPostsFromFavouriteCategoryQuery, Success<IEnumerable<FavouriteCategoryResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.FavouriteCategory> FavouriteCategoryDbSet;
    private readonly IMongoCollection<Domain.Models.User> UserDbSet;

    public GetAllPostsFromFavouriteCategoryQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        FavouriteCategoryDbSet = Database.GetCollection<Domain.Models.FavouriteCategory>(typeof(Domain.Models.FavouriteCategory).Name);
        UserDbSet = Database.GetCollection<Domain.Models.User>(typeof(Domain.Models.User).Name);
    }
    public async Task<Result<Success<IEnumerable<FavouriteCategoryResponse>>>> Handle(GetAllPostsFromFavouriteCategoryQuery request, CancellationToken cancellationToken)
    {
        // Check User existed
        var userFound = await UserDbSet.Find(x => x.Id.ToString() == request.UserId).FirstOrDefaultAsync(cancellationToken) ?? throw new UserException.UserNotFoundException();
        // Get all Categories with join query
        var favouriteCategories = await GetFavouriteCategoriesWithJoinQueryAsync(request.UserId, cancellationToken);
        // Mapping List Bson Documents to List Favourite Categories Response
        var result = MapListBsonDocumentsToListFavouriteCategoriesResponse(favouriteCategories);
        // Return Result
        return Result.Success(new Success<IEnumerable<FavouriteCategoryResponse>>(FavouriteCategoryMessage.GetAllPostsFromFavouriteCategorySuccessfully.GetMessage().Code, FavouriteCategoryMessage.GetAllPostsFromFavouriteCategorySuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<BsonDocument>> GetFavouriteCategoriesWithJoinQueryAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await FavouriteCategoryDbSet.Aggregate()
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

        // Merge post with user data
        .AppendStage<BsonDocument>(new BsonDocument("$addFields",
            new BsonDocument("posts.user", "$post_user")
        ))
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
            { "favouriteCategoryId", 1 },  // Use favouriteCategoryId here
            { "category._id", 1 },
            { "category.name", 1 },
            { "category.image", 1 },
            //{ "posts", new BsonDocument("$slice", new BsonArray { "$posts", 3 }) },  // only 3 posts
            { "posts._id", 1 },
            { "posts.title", 1 },
            { "posts.image", 1 },
            { "posts.created_date", 1 },
            { "posts.user._id", 1 },
            { "posts.user.full_name", 1 },
            { "posts.user.public_url", 1 },
        })

        .ToListAsync(cancellationToken);
        return documents;
    }

    public IEnumerable<FavouriteCategoryResponse> MapListBsonDocumentsToListFavouriteCategoriesResponse(IEnumerable<BsonDocument> documents)
    {
        var favouriteCategoryResponses = documents.Select(favouriteCategory => {
            // Convert Post Documents to PostDTOs
            var postDTOs = new List<PostDTO>();
            var postBsonDocuments = favouriteCategory["posts"].AsBsonArray;
            postBsonDocuments.ForEach(post =>
            {
                var postBsonDocument = post.AsBsonDocument;
                if (postBsonDocument.Contains("_id"))
                {
                    var postDTO = new PostDTO
                    {
                        Id = postBsonDocument["_id"].AsObjectId.ToString(),
                        Title = postBsonDocument["title"].AsString,
                        ImageUrl = postBsonDocument["image"]["public_url"].AsString,
                        CreatedDate = postBsonDocument["created_date"].ToUniversalTime(),
                        User = new UserDTO
                        {
                            Id = postBsonDocument["user"]["_id"].AsString,
                            FullName = postBsonDocument["user"]["full_name"].AsString,
                            ImageUrl = postBsonDocument["user"]["public_url"].AsString
                        }
                    };
                    postDTOs.Add(postDTO);
                }
            });
            // Convert BsonDocuments to FavouriteCategoriesResponse
            return new FavouriteCategoryResponse(
                favouriteCategory["favouriteCategoryId"].AsObjectId.ToString(),
                new CategoryDTO
                {
                    Id = favouriteCategory["category"]["_id"].AsObjectId.ToString(),
                    Name = favouriteCategory["category"]["name"].AsString,
                    ImageUrl = favouriteCategory["category"]["image"]["public_url"].AsString
                },
                postDTOs.Take(3).ToList()
            );
          }).ToList();
        return favouriteCategoryResponses;
    }
}
