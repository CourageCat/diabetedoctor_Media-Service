using MediaService.Contract.Services.BookMark;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity;
using MediaService.Domain.Abstractions;

namespace MediaService.Application.UseCase.V1.Queries.BookMark;
public sealed class GetAllPostsFromBookMarkQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllPostsFromBookMarkQuery, Success<IEnumerable<BookMarkResponse>>>
{
    public async Task<Result<Success<IEnumerable<BookMarkResponse>>>> Handle(GetAllPostsFromBookMarkQuery request, CancellationToken cancellationToken)
    {       
        var result = await GetBookMarksByUserIdWithJoinQueryAsync(request.UserId, cancellationToken);
        return Result.Success(new Success<IEnumerable<BookMarkResponse>>(BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<BookMarkResponse>> GetBookMarksByUserIdWithJoinQueryAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await context.BookMarks.Aggregate()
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
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument
            {
                { "post.user", "$user" },
                { "post.image_url", "$post.image.public_url" },
                { "post.category.image_url", "$post.category.image.public_url" },
                { "post.user._id", "$post.user.user_id._id" }
            }))
            .Sort(Builders<BsonDocument>.Sort.Descending("created_date"))
            .Project(new BsonDocument
            {
                { "created_date", 1},
                { "post", 1 }
            })
            .As<BookMarkResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
