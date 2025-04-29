using LinqKit;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using static MediaService.Contract.DTOs.PostDTOs.PostResponseDTO;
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

        var userBookMarkedId = request.FilterParams.UserBookMarkedId;
        var postsAfterFilter = await GetPostsWithFilterAndJoinQueryAsync(filterExpression, userBookMarkedId, cancellationToken);

        var postsAfterMapping = MapListBsonDocumentsToListPostResponses(postsAfterFilter);

        var postsAfterSorted = SortingPosts(postsAfterMapping, request.SortType, request.IsSortASC);

        var postsAfterPaging = PagingPosts(postsAfterSorted, request.PageIndex, request.PageSize);
        var totalCount = postsAfterMapping.Count();
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);

        var result = new PagedResult<PostResponse>(postsAfterPaging.ToList(), request.PageIndex, request.PageSize, totalCount, totalPages);
        return Result.Success(new Success<PagedResult<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    public Expression<Func<Domain.Models.Post, bool>> GetExpressionFilter(PostFilter filter)
    {
        var parameter = Expression.Parameter(typeof(Domain.Models.Post), "post");
        Expression body = Expression.Constant(true);

        // Title filter
        if (!string.IsNullOrEmpty(filter.Title))
        {
            var titleProperty = Expression.Property(parameter, nameof(Domain.Models.Post.TitleNormalize));
            var normalizeValue = Expression.Constant(_normalizeService.GetNormalizeString(filter.Title));
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) }) ?? throw new InvalidOperationException("Could not find 'string.Contains(string)' method.");
            var containsExpression = Expression.Call(titleProperty, containsMethod, normalizeValue);
            body = Expression.AndAlso(body, containsExpression);
        }

        // Content filter
        if (!string.IsNullOrEmpty(filter.Content))
        {
            var contentProperty = Expression.Property(parameter, nameof(Domain.Models.Post.Content));
            var contentValue = Expression.Constant(filter.Content);
            var containsMethod = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) }) ?? throw new InvalidOperationException("Could not find 'string.Contains(string)' method.");
            var containsExpression = Expression.Call(contentProperty, containsMethod, contentValue);
            body = Expression.AndAlso(body, containsExpression);
        }

        // CategoryId filter
        if (!string.IsNullOrEmpty(filter.CategoryId))
        {
            var categoryProperty = Expression.Property(parameter, nameof(Domain.Models.Post.CategoryId));
            var categoryValue = Expression.Constant(filter.CategoryId);
            var toStringMethod = typeof(object).GetMethod("ToString") ?? throw new InvalidOperationException("Could not find 'string.Contains(string)' method.");
            var categoryToString = Expression.Call(categoryProperty, toStringMethod);
            var categoryEquals = Expression.Equal(categoryToString, categoryValue);
            body = Expression.AndAlso(body, categoryEquals);
        }

        // UserCreatedId filter
        if (!string.IsNullOrEmpty(filter.UserCreatedId))
        {
            var userProperty = Expression.Property(parameter, nameof(Domain.Models.Post.UserId));
            var userValue = Expression.Constant(filter.UserCreatedId);
            var userEquals = Expression.Equal(userProperty, userValue);
            body = Expression.AndAlso(body, userEquals);
        }

        return Expression.Lambda<Func<Domain.Models.Post, bool>>(body, parameter);
    }

    public async Task<IEnumerable<BsonDocument>> GetPostsWithFilterAndJoinQueryAsync(Expression<Func<Domain.Models.Post, bool>> filterExpression, string userBookMarkedId, CancellationToken cancellationToken)
    {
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
            // Select fields
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "title", 1 },
                { "image", 1 },
                { "created_date", 1 },
                { "category._id", 1 },
                { "category.name", 1 },
                { "category.image", 1 },
                { "user._id", 1 },
                { "user.full_name", 1 },
                { "user.public_url", 1 },
                { "is_bookmarked", 1 }
            })
            .ToListAsync(cancellationToken);
        return documents;
    }

    public IEnumerable<PostResponse> MapListBsonDocumentsToListPostResponses(IEnumerable<BsonDocument> documents)
    {
        var postResponses = documents.Select(post => new PostResponse(
            post["_id"].AsObjectId.ToString(),
            post["title"].AsString,
            null,
            post["image"]["public_url"].AsString,
            null,
            post["created_date"].ToUniversalTime(),
            new CategoryDTO
            {
                Id = post["category"]["_id"].AsObjectId.ToString(),
                Name = post["category"]["name"].AsString,
                ImageUrl = post["category"]["image"]["public_url"].AsString
            },
            new UserDTO
            {
                Id = post["user"]["_id"].AsString,
                FullName = post["user"]["full_name"].AsString,
                ImageUrl = post["user"]["public_url"].AsString
            },
            post["is_bookmarked"].AsBoolean
        )).ToList();
        return postResponses;
    }

    public IEnumerable<PostResponse> PagingPosts(IEnumerable<PostResponse> posts, int pageIndex, int pageSize)
    {
        pageIndex = pageIndex <= 0 ? 1 : pageIndex;
        pageSize = pageSize <= 0 ? 10 : pageSize;

        var pagedItems = posts
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();
        return pagedItems;
    }

    public IEnumerable<PostResponse> SortingPosts(IEnumerable<PostResponse> posts, string sortType, bool isASC )
    {
        var postsSorted = sortType switch
        {
            "CreatedDate" => !isASC ? posts.OrderByDescending(x => x.CreatedDate) : posts.OrderBy(p => p.CreatedDate),
            _ => !isASC ? posts.OrderByDescending(p => p.Id) : posts.OrderBy(p => p.Id)
        };
        return postsSorted;
    }
}
