using MediaService.Contract.Services.Post;
using MongoDB.Bson;
using MongoDB.Driver;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetTopViewPostsQueryHandler(IMongoDbContext mongoDbContext) : IQueryHandler<GetTopViewPostsQuery, Success<IEnumerable<PostResponse>>>
{
    public async Task<Result<Success<IEnumerable<PostResponse>>>> Handle(GetTopViewPostsQuery request, CancellationToken cancellationToken)
    {
        // Subtracting a number of days from the current date
        var targetDate = DateTime.Now.AddDays(-request.NumberOfDays);
        // Get Top Posts from Date Interval
        var recentPosts = await GetPostsAsync(request.NumberOfPosts, targetDate, DateTime.Now, cancellationToken);
        var result = recentPosts.ToList();
        // If Number of Top Posts < number of Posts in request => Get the remain from Date < Date Interval
        if (recentPosts.ToList().Count < request.NumberOfPosts)
        {
            var numberOfPostsRemain = request.NumberOfPosts - recentPosts.ToList().Count;
            var fallbackPosts = await GetPostsAsync(numberOfPostsRemain, DateTime.MinValue, targetDate, cancellationToken);
            result.AddRange(fallbackPosts.ToList());
        }
        result = result.OrderByDescending(post => post.View).ToList();
        return Result.Success(new Success<IEnumerable<PostResponse>>(
            PostMessage.GetAllPostsSuccessfully.GetMessage().Code,
            PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    private async Task<IEnumerable<PostResponse>> GetPostsAsync(int numberOfPosts, DateTime startDate, DateTime endDate, CancellationToken cancellationToken)
    {
        var postProjection = new BsonDocument()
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
        };
        var documents = await mongoDbContext.Posts.Aggregate()
            .Match(x => x.CreatedDate >= startDate && x.CreatedDate <= endDate)
            .Sort(Builders<Domain.Models.Post>.Sort.Descending(x => x.View))
            .Limit(numberOfPosts)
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
            .Project(postProjection)
            .As<PostResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
