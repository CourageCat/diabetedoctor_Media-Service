using MediaService.Contract.Services.BookMark;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity;

namespace MediaService.Application.UseCase.V1.Queries.BookMark;
public sealed class GetAllPostsFromBookMarkQueryHandler : IQueryHandler<GetAllPostsFromBookMarkQuery, Success<IEnumerable<BookMarkResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.BookMark> DbSet;

    public GetAllPostsFromBookMarkQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.BookMark>(typeof(Domain.Models.BookMark).Name);
    }

    public async Task<Result<Success<IEnumerable<BookMarkResponse>>>> Handle(GetAllPostsFromBookMarkQuery request, CancellationToken cancellationToken)
    {       
        var result = await GetBookMarksByUserIdWithJoinQueryAsync(request.UserId, cancellationToken);
        return Result.Success(new Success<IEnumerable<BookMarkResponse>>(BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<BookMarkResponse>> GetBookMarksByUserIdWithJoinQueryAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await DbSet.Aggregate()
            .Match(x => x.UserId == userId)
            .Lookup(
                foreignCollectionName: "Post",
                localField: "post_id",
                foreignField: "_id",
                @as: "post"
            )
            .Unwind("post", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .Lookup(
                foreignCollectionName: "Category",
                localField: "post.category_id",
                foreignField: "_id",
                @as: "category"
            )
            .Unwind("category", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("post.category", "$category")))
            .Lookup(
                foreignCollectionName: "User",
                localField: "post.user_id",
                foreignField: "_id",
                @as: "user"
            )
            .Unwind("user", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("post.user", "$user")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("post.image_url", "$post.image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("post.category.image_url", "$post.category.image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("post.user.user_id._id", "$post.user.user_id._id")))
            .AppendStage<BsonDocument>(new BsonDocument("$sort", new BsonDocument("created_date", -1)))
            .Project(new BsonDocument
            {
                { "created_date", 1},
                { "post._id", 1 },
                { "post.title", 1 },
                { "post.image_url", 1 },
                { "post.created_date", 1 },
                { "post.view", 1 },
                { "post.category._id", 1 },
                { "post.category.name", 1 },
                { "post.category.image_url", 1 },
                { "post.user.user_id._id", 1 },
                { "post.user.full_name", 1 },
                { "post.user.public_url", 1 }
            })
            .As<BookMarkResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
