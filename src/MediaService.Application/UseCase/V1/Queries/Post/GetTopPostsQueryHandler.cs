using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Persistence;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Drawing.Printing;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetTopPostsQueryHandler : IQueryHandler<GetTopPostsQuery, Success<IEnumerable<PostResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Post> DbSet;
    public GetTopPostsQueryHandler(MongoDbContext context, INormalizeService normalizeService)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Post>(typeof(Domain.Models.Post).Name);
    }

    public async Task<Result<Success<IEnumerable<PostResponse>>>> Handle(GetTopPostsQuery request, CancellationToken cancellationToken)
    {
        var result = await GetTopPostsAsync(request.NumberOfPosts, request.NumberOfDays, cancellationToken);
        return Result.Success(new Success<IEnumerable<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<PostResponse>> GetTopPostsAsync(int numberOfPosts, int numberOfDays, CancellationToken cancellationToken)
    {
        var recentThreshold = DateTime.UtcNow.Date.AddDays(numberOfDays);
        var fallbackLimit = numberOfPosts * 2;

        var documents = await DbSet.Aggregate()
            .Match(x => x.CreatedDate >= DateTime.Now.AddDays(-numberOfDays) && x.CreatedDate <= DateTime.Now)
            .Lookup(
                foreignCollectionName: "Category",
                localField: "category_id",
                foreignField: "_id",
                @as: "category"
            )
            .Unwind("category", new AggregateUnwindOptions<BsonDocument> { PreserveNullAndEmptyArrays = true })

            .Lookup(
                foreignCollectionName: "User",
                localField: "user_id",
                foreignField: "_id",
                @as: "user"
            )
            .Unwind("user", new AggregateUnwindOptions<BsonDocument> { PreserveNullAndEmptyArrays = true })

            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("category.image_url", "$category.image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("user._id", "$user.user_id._id")))

            .AppendStage<BsonDocument>(new BsonDocument("$sort", new BsonDocument("view", -1)))
            .AppendStage<BsonDocument>(new BsonDocument("$limit", numberOfPosts))
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "title", 1 },
                { "image_url", 1 },
                { "created_date", 1 },
                { "view", 1 },
                { "category._id", 1 },
                { "category.name", 1 },
                { "category.image_url", 1 },
                { "user._id", 1 },
                { "user.full_name", 1 },
                { "user.public_url", 1 }
            })
            .As<PostResponse>()
            .ToListAsync(cancellationToken);

        return documents;

    }
}
