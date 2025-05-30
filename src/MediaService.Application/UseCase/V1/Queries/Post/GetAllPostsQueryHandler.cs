using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Persistence;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Text;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetAllPostsQueryHandler(IMongoDbContext context, INormalizeService normalizeService) : IQueryHandler<GetAllPostsQuery, Success<PagedList<PostResponse>>>
{
    public async Task<Result<Success<PagedList<PostResponse>>>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
    {
        var filter = request.FilterParams;
        var filterExpression = GetExpressionFilter(filter, request.IsSortASC, null);
        var totalCount = (await context.Posts.Aggregate()
            .Match(filterExpression)
            .AppendStage<BsonDocument>(new BsonDocument("$count", "total"))
            .FirstOrDefaultAsync(cancellationToken))?["total"].AsInt32 ?? 0;
        if (totalCount == 0)
        {
            // Return empty List<PostResponse>
            return Result.Success(new Success<PagedList<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, PagedList<PostResponse>.Create(new List<PostResponse>(), 0, request.PageSize, "", false)));
        }
        filterExpression = GetExpressionFilter(filter, request.IsSortASC, request.Cursor);
        var postsFound = await GetPostsAsync(filterExpression, filter.UserBookMarkedId, request.SortType, request.IsSortASC, request.Cursor, request.PageSize, cancellationToken);
        var hasNext = postsFound.Count > request.PageSize;
        if (hasNext)
        {
            postsFound.RemoveRange(request.PageSize, postsFound.Count - request.PageSize);
        }
        var result = PagedList<PostResponse>.Create(postsFound.ToList(), totalCount, request.PageSize, hasNext ? postsFound[^1].Id : "", hasNext);
        return Result.Success(new Success<PagedList<PostResponse>>(
            PostMessage.GetAllPostsSuccessfully.GetMessage().Code,
            PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    private FilterDefinition<Domain.Models.Post> GetExpressionFilter(PostFilter filter, bool isASC, string? cursor)
    {
        var builder = Builders<Domain.Models.Post>.Filter;
        var filters = new List<FilterDefinition<Domain.Models.Post>>();
        if (!string.IsNullOrWhiteSpace(cursor))
        {
            if (isASC)
            {
                filters.Add(builder.Gt(x => x.Id, ObjectId.Parse(cursor)));
            }
            else
            {
                filters.Add(builder.Lt(x => x.Id, ObjectId.Parse(cursor)));
            }
        }
        // Title filter
        if (!string.IsNullOrEmpty(filter.Title))
        {
            filters.Add(builder.Regex(x => x.TitleNormalize, new BsonRegularExpression(normalizeService.GetNormalizeString(filter.Title), "i")));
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


    private async Task<List<PostResponse>> GetPostsAsync(FilterDefinition<Domain.Models.Post> filterExpression, string? userBookMarkedId, string sortType, bool isASC, string? Cursor, int pageSize, CancellationToken cancellationToken)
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
            },
            { "is_bookmarked", 1 },
            { "word_count", 1 }
        };
        // Sorting stage
        var sortDefinition = isASC ? Builders<Domain.Models.Post>.Sort.Ascending(post => post.Id) : Builders<Domain.Models.Post>.Sort.Descending(post => post.Id);

        var documents = await context.Posts.Aggregate()
            .Sort(sortDefinition)
            // Filter
            .Match(filterExpression)
            .Limit(pageSize + 1)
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
                foreignField: "user_id",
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
                        { "userId", userBookMarkedId != null ? userBookMarkedId : ""}
                    }
                },
                { "pipeline", new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("$expr",
                            new BsonDocument("$and", new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$post_id", "$$postId" }),
                                new BsonDocument("$eq", new BsonArray { "$user_id._id", "$$userId" })
                            })
                        ))
                    }
                },
                { "as", "bookmark" }
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("is_bookmarked",
                    new BsonDocument("$gt", new BsonArray
                        {
                            new BsonDocument("$size", "$bookmark"),
                            0
                        }
                    )
                )
            ))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("word_count",
                    new BsonDocument("$size", new BsonDocument("$split", new BsonArray {
                        "$content",
                        " "
                    }))
                )
            ))
            // Select fields
            .Project(postProjection)
            .As<PostResponse>()
            .ToListAsync(cancellationToken);
        return documents;
    }
}
