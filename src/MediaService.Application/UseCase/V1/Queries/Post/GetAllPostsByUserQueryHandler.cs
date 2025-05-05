using LinqKit;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Drawing.Printing;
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
        var postsFound = await GetPostsAsync(filterExpression, userBookMarkedId, request.SortType, request.IsSortASC, request.PageIndex, request.PageSize, cancellationToken);
        var postsAfterMapping = MapListBsonDocumentsToListPostResponses(postsFound);
        var countResult = await DbSet.Aggregate()
                    .Match(filterExpression)
                    .AppendStage<BsonDocument>(new BsonDocument("$count", "total"))
                    .FirstOrDefaultAsync(cancellationToken);
        var totalCount = countResult?["total"].AsInt32 ?? 0;
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);

        var result = new PagedResult<PostResponse>(postsAfterMapping.ToList(), request.PageIndex, request.PageSize, totalCount, totalPages);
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
            body = Expression.OrElse(body, containsExpression);
        }

        // CategoryId filter
        if (!string.IsNullOrEmpty(filter.CategoryId))
        {
            var categoryProperty = Expression.Property(parameter, nameof(Domain.Models.Post.CategoryId));
            var categoryValue = Expression.Constant(filter.CategoryId);
            var toStringMethod = typeof(object).GetMethod("ToString") ?? throw new InvalidOperationException("Could not find 'string.Contains(string)' method.");
            var categoryToString = Expression.Call(categoryProperty, toStringMethod);
            var categoryEquals = Expression.Equal(categoryToString, categoryValue);
            body = Expression.OrElse(body, categoryEquals);
        }

        // UserCreatedId filter
        if (!string.IsNullOrEmpty(filter.UserCreatedId))
        {
            var userProperty = Expression.Property(parameter, nameof(Domain.Models.Post.UserId));
            var userValue = Expression.Constant(filter.UserCreatedId);
            var userEquals = Expression.Equal(userProperty, userValue);
            body = Expression.OrElse(body, userEquals);
        }

        return Expression.Lambda<Func<Domain.Models.Post, bool>>(body, parameter);
    }

    public async Task<IEnumerable<BsonDocument>> GetPostsAsync(Expression<Func<Domain.Models.Post, bool>> filterExpression, string userBookMarkedId, string sortType, bool isASC, int pageIndex, int pageSize, CancellationToken cancellationToken)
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
                { "image", 1 },
                { "created_date", 1 },
                { "category._id", 1 },
                { "category.name", 1 },
                { "category.image", 1 },
                { "user.user_id._id", 1 },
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
                Id = post["user"]["user_id"]["_id"].AsString,
                FullName = post["user"]["full_name"].AsString,
                ImageUrl = post["user"]["public_url"].AsString
            },
            post["is_bookmarked"].AsBoolean
        )).ToList();
        return postResponses;
    }
}
