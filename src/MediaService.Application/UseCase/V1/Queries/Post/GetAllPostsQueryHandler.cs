using MediaService.Contract.DTOs.PostDTOs;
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
        var filterExpression = GetExpressionFilter(filter, null);
        var totalCount = (await context.Posts.Aggregate()
            .Match(filterExpression)
            .AppendStage<BsonDocument>(new BsonDocument("$count", "total"))
            .FirstOrDefaultAsync(cancellationToken))?["total"].AsInt32 ?? 0;
        if (totalCount == 0)
        {
            // Return empty List<PostResponse>
            return Result.Success(new Success<PagedList<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, PagedList<PostResponse>.Create(new List<PostResponse>(), 0, request.PageSize, "", false)));
        }
        filterExpression = GetExpressionFilter(filter, request.Cursor);
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);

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

    private FilterDefinition<Domain.Models.Post> GetExpressionFilter(PostFilter filter, string? cursor)
    {
        var builder = Builders<Domain.Models.Post>.Filter;
        var filters = new List<FilterDefinition<Domain.Models.Post>>();
        if (!string.IsNullOrWhiteSpace(cursor))
        {
            filters.Add(builder.Lt(notification => notification.Id, ObjectId.Parse(cursor)));
        }
        // Title filter
        if (!string.IsNullOrEmpty(filter.Title))
        {
            conditions.Add("title", filter.Title); // Convert to camelCase
        }
        // Content filter
        if (!string.IsNullOrEmpty(filter.Content))
        {
            conditions.Add("content", filter.Content); // Convert to camelCase
        }
        return conditions;
    }

    private Dictionary<string, object> GetMustConditions(PostFilter filter)
    {
        var conditions = new Dictionary<string, object>();
        // CategoryId filter
        if (!string.IsNullOrEmpty(filter.CategoryId))
        {
            conditions.Add("categoryId", filter.CategoryId); // Convert to camelCase
        }
        // UserCreatedId filter
        if (!string.IsNullOrEmpty(filter.UserCreatedId))
        {
            conditions.Add("userId", filter.UserCreatedId); // Convert to camelCase
        }
        return conditions;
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
            // Filter
            .Match(p => ids.Contains(p.Id))
            .Sort(sortDefinition)
            .Skip(skip)
            .Limit(pageSize)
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
