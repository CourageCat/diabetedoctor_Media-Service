using LinqKit;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Drawing.Printing;
using System.Linq.Expressions;
using System.Threading;
using static MediaService.Contract.DTOs.PostDTOs.PostResponseDTO;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetAllPostsByUserQueryHandler : IQueryHandler<GetAllPostsByUserQuery, Success<PagedResult<PostResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Post> DbSet;
    public GetAllPostsByUserQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Post>(typeof(Domain.Models.Post).Name);
    }

    public async Task<Result<Success<PagedResult<PostResponse>>>> Handle(GetAllPostsByUserQuery request, CancellationToken cancellationToken)
    {
        // Get Filter Expression from request
        var filter = request.FilterParams;
        var filterExpression = GetExpressionFilter(filter);
        // Filter posts and join query
        var userBookMarkedId = request.FilterParams.UserBookMarkedId;
        var postsAfterFilter = await GetPostsWithFilterAndJoinQueryAsync(filterExpression, userBookMarkedId, cancellationToken);
        // Map BsonDocument to PostResponse
        var postsAfterMapping = MapListBsonDocumentsToListPostResponses(postsAfterFilter);
        // Paging posts
        var postsAfterPaging = PagingPosts(postsAfterMapping, request.PageIndex, request.PageSize);
        // Sorting posts
        var postsAfterSorted = SortingPosts(postsAfterPaging, request.SortType, request.IsSortASC);
        // Count TotalCount
        var totalCount = postsAfterSorted.Count();

        // Count TotalPages
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);
        // Return result
        var result = new PagedResult<PostResponse>(postsAfterSorted.ToList(), request.PageIndex, request.PageSize, totalCount, totalPages);
        return Result.Success(new Success<PagedResult<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    public Expression<Func<Domain.Models.Post, bool>> GetExpressionFilter(PostFilter filter)
    {
        return post =>
            (string.IsNullOrEmpty(filter.Title) || post.Title.Contains(filter.Title)) &&
            (string.IsNullOrEmpty(filter.Content) || post.Content == filter.Content) &&
            (string.IsNullOrEmpty(filter.CategoryId) || post.CategoryId.ToString() == filter.CategoryId) &&
            (string.IsNullOrEmpty(filter.UserCreatedId) || post.UserId == filter.UserCreatedId);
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

    public IEnumerable<PostResponse> SortingPosts(IEnumerable<PostResponse> posts, SortType sortType, bool isASC )
    {
        var postsSorted = sortType switch
        {
            SortType.CreatedDate => !isASC ? posts.OrderByDescending(x => x.CreatedDate) : posts.OrderBy(p => p.CreatedDate),
            _ => !isASC ? posts.OrderByDescending(p => p.Id) : posts.OrderBy(p => p.Id)
        };
        return postsSorted;
    }
}
