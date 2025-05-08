using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetAllPostsByUserQueryHandler : IQueryHandler<GetAllPostsByUserQuery, Success<PagedResult<PostResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Post> DbSet;
    private readonly INormalizeService _normalizeService;
    public GetAllPostsByUserQueryHandler(MongoDbContext context, INormalizeService normalizeService)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Post>(typeof(Domain.Models.Post).Name);
        _normalizeService = normalizeService;
    }

    public async Task<Result<Success<PagedResult<PostResponse>>>> Handle(GetAllPostsByUserQuery request, CancellationToken cancellationToken)
    {
        var filter = request.FilterParams;
        var filterExpression = GetExpressionFilter(filter);
        var totalCount = (await DbSet.Aggregate()
            .Match(filterExpression)
            .AppendStage<BsonDocument>(new BsonDocument("$count", "total"))
            .FirstOrDefaultAsync(cancellationToken))?["total"].AsInt32 ?? 0;
        if (totalCount == 0)
        {
            // Return empty List<PostResponse>
            return Result.Success(new Success<PagedResult<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, new PagedResult<PostResponse>(new List<PostResponse>(), request.PageIndex, request.PageSize, 0, 0)));
        }
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);

        var userBookMarkedId = request.FilterParams.UserBookMarkedId;
        var postsFound = await GetPostsAsync(filterExpression, userBookMarkedId, request.SortType, request.IsSortASC, request.PageIndex, request.PageSize, cancellationToken);

        var result = new PagedResult<PostResponse>(postsFound.ToList(), request.PageIndex, request.PageSize, totalCount, totalPages);
        return Result.Success(new Success<PagedResult<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    public FilterDefinition<Domain.Models.Post> GetExpressionFilter(PostFilter filter)
    {
        var builder = Builders<Domain.Models.Post>.Filter;
        var filters = new List<FilterDefinition<Domain.Models.Post>>();

        // Title filter
        if (!string.IsNullOrEmpty(filter.Title))
        {
            filters.Add(builder.Regex(x => x.TitleNormalize, new BsonRegularExpression(_normalizeService.GetNormalizeString(filter.Title), "i")));
        }
        // Content filter
        if (!string.IsNullOrEmpty(filter.Content))
        {
            filters.Add(builder.Regex(x => x.Content, new BsonRegularExpression(filter.Content, "i")));
        }

        // CategoryId filter
        if (!string.IsNullOrEmpty(filter.CategoryId))
        {
            filters.Add(builder.Eq(x => x.CategoryId, ObjectId.Parse(filter.CategoryId)));
        }
        return filters.Count != 0 ? builder.Or(filters) : builder.Empty;
    }

    public async Task<IEnumerable<PostResponse>> GetPostsAsync(FilterDefinition<Domain.Models.Post> filterExpression, string? userBookMarkedId, string sortType, bool isASC, int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        // Sorting stage
        var sortDefinition = new BsonDocument(sortType switch
        {
            "CreatedDate" => "created_date",
            _ => "_id"
        }, isASC ? 1 : -1);

        // Paging values
        pageIndex = pageIndex <= 0 ? 1 : pageIndex;
        pageSize = pageSize <= 0 ? 10 : pageSize;
        var skip = (pageIndex - 1) * pageSize;

        var documents = await DbSet.Aggregate()
            // Filter
            .Match(filterExpression)
            // Join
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
            .Lookup(
                foreignCollectionName: "User",
                localField: "user_id",
                foreignField: "_id",
                @as: "user"
            )
            .Unwind("user", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            // Check if User has Add Post To BookMark or not
            .AppendStage<BsonDocument>(new BsonDocument("$lookup", new BsonDocument
            {
                { "from", "BookMark" },
                { "let", new BsonDocument
                    {
                    { "postId", "$_id" },
                        { "userId", userBookMarkedId }
                    }
                },
                { "pipeline", new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("$expr",
                            new BsonDocument("$and", new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$post_id", "$$postId" }),
                                new BsonDocument("$eq", new BsonArray { "$user_id", "$$userId" })
                            })
                        ))
                    }
                },
                { "as", "bookmark" }
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("is_bookmarked",
                    new BsonDocument("$gt", new BsonArray
                        { new BsonDocument("$size", "$bookmark"),0 }
                    )
                )
            ))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("category.image_url", "$category.image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("user._id", "$user.user_id._id")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("is_bookmarked", new BsonDocument("$gt", new BsonArray { new BsonDocument("$size", "$bookmark"), 0 }))))
            // Sorting
            .AppendStage<BsonDocument>(new BsonDocument("$sort", sortDefinition))
            // Paging
            .AppendStage<BsonDocument>(new BsonDocument("$skip", skip))
            .AppendStage<BsonDocument>(new BsonDocument("$limit", pageSize))
            // Select fields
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
                { "user.public_url", 1 },               
                { "is_bookmarked", 1 }
            })
            .As<PostResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
