using MediaService.Contract.Services.BookMark;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity;
using MediaService.Domain.Abstractions;
using MediaService.Domain.ValueObjects;

namespace MediaService.Application.UseCase.V1.Queries.BookMark;
public sealed class GetAllPostsFromBookMarkQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllPostsFromBookMarkQuery, Success<IEnumerable<BookMarkResponse>>>
{
    public async Task<Result<Success<IEnumerable<BookMarkResponse>>>> Handle(GetAllPostsFromBookMarkQuery request, CancellationToken cancellationToken)
    {
        var bookmarkProjection = new BsonDocument()
        {
            { "created_date", 1},
            {
                "post", new BsonDocument
                {
                    { "_id", 1 },
                    { "title", 1 },
                    { "image_url", "$image.public_url" },
                    { "created_date", 1 },
                    { "view", 1 },
                    {
                        "category", new BsonDocument
                        {
                            { "_id", "$category._id" },
                            { "name", "$category.name" },
                            { "image_url", "$category.image.public_url" },
                        }
                    },
                    {
                        "user", new BsonDocument
                        {
                            { "_id", "$user.user_id._id" },
                            { "full_name", "$user.full_name" },
                            { "public_url", "$user.avatar.public_url" },
                        }
                    }
                }
            }
        };
        var filter = Builders<Domain.Models.BookMark>.Filter.Eq(bm => bm.UserId, UserId.Of(request.UserId));
        var result = await context.BookMarks.Aggregate()
            .Match(filter)
            .Sort(Builders<Domain.Models.BookMark>.Sort.Descending(bookmark => bookmark.CreatedDate))
            .Lookup(
                foreignCollectionName: nameof(Domain.Models.Post),
                localField: "post_id",
                foreignField: "_id",
                @as: "post"
            )
            .Unwind("post", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .Lookup(
                foreignCollectionName: nameof(Domain.Models.Category),
                localField: "post.category_id",
                foreignField: "_id",
                @as: "category"
            )
            .Unwind("category", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .Lookup(
                foreignCollectionName: nameof(Domain.Models.User),
                localField: "post.user_id",
                foreignField: "_id",
                @as: "user"
            )
            .Unwind("user", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .Project(bookmarkProjection)
            .As<BookMarkResponse>()
            .ToListAsync(cancellationToken);
        return Result.Success(new Success<IEnumerable<BookMarkResponse>>(
            BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Code,
            BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Message, result));
    }
}
