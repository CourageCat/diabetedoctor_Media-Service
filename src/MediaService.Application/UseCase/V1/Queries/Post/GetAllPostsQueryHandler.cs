using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Text;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetAllPostsQueryHandler(IMongoDbContext context, ISearchEngineService<PostSearchDTO> searchEngineService) : IQueryHandler<GetAllPostsQuery, Success<PagedList<PostResponse>>>
{
    public async Task<Result<Success<PagedList<PostResponse>>>> Handle(GetAllPostsQuery request, CancellationToken cancellationToken)
    {
        var totalCount = await searchEngineService.Count(GetShouldConditions(request.FilterParams), GetMustConditions(request.FilterParams), cancellationToken);
        if (totalCount == 0)
        {
            // Return empty List<PostResponse>
            return Result.Success(new Success<PagedList<PostResponse>>(PostMessage.GetAllPostsSuccessfully.GetMessage().Code, PostMessage.GetAllPostsSuccessfully.GetMessage().Message, PagedList<PostResponse>.Create(new List<PostResponse>(), 0, request.PageSize, "", false)));
        }
        var totalPages = Math.Ceiling(totalCount / (double)request.PageSize);

        var postsFromSearchEngine = await searchEngineService.Search(request.Cursor, request.PageSize, request.SortType, GetSortType(request.SortType), request.IsSortASC, GetShouldConditions(request.FilterParams), GetMustConditions(request.FilterParams), cancellationToken);
        var hasNext = postsFromSearchEngine.Count > request.PageSize;
        var nextCursor = "";
        if (hasNext)
        {
            postsFromSearchEngine.RemoveRange(request.PageSize, postsFromSearchEngine.Count - request.PageSize);
            var lastPost = postsFromSearchEngine.ToList()[^1];
            nextCursor = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{GetFirstCursorValue(lastPost, request.SortType)}|{lastPost.Id}"));
        }
        var listIdsSearch = postsFromSearchEngine.Select(x => ObjectId.Parse(x.Id)).ToList();
        var postsFound = await GetPostsAsync(listIdsSearch, request.SortType, request.IsSortASC, request.FilterParams.UserBookMarkedId, cancellationToken);
        var result = PagedList<PostResponse>.Create(postsFound.ToList(), (int)totalCount, request.PageSize, nextCursor, hasNext);
        return Result.Success(new Success<PagedList<PostResponse>>(
            PostMessage.GetAllPostsSuccessfully.GetMessage().Code,
            PostMessage.GetAllPostsSuccessfully.GetMessage().Message, result));
    }

    private string GetFirstCursorValue(PostSearchDTO post, string sortType)
    {
        var result = sortType switch
        {
            "id" => post.Id,
            "title" => post.Title,
            "createdDate" => post.CreatedDate,
            "view" => post.View.ToString(),
            _ => post.Id,
        };
        return result;
    }

    private Type GetSortType(string sortType)
    {
        var type = sortType switch
        {
            "title" => typeof(string),
            "content" => typeof(string),
            _ => typeof(object)
        };
        return type;
    }

    private Dictionary<string, string> GetShouldConditions(PostFilter filter)
    {
        var conditions = new Dictionary<string, string>();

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


    private async Task<IEnumerable<PostResponse>> GetPostsAsync(List<ObjectId> ids, string sortType, bool isSortAsc, string? userBookMarkedId, CancellationToken cancellationToken)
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
        var sortDefinition = isSortAsc ? Builders<Domain.Models.Post>.Sort.Ascending(new StringFieldDefinition<Domain.Models.Post>(sortType)).Ascending(post => post.Id) : Builders<Domain.Models.Post>.Sort.Descending(new StringFieldDefinition<Domain.Models.Post>(sortType)).Descending(post => post.Id);
        var documents = await context.Posts.Aggregate()
            // Filter
            .Match(p => ids.Contains(p.Id))
            .Sort(sortDefinition)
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
