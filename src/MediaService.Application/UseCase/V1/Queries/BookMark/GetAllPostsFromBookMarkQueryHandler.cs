using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity;
using System.Linq;
using static MediaService.Contract.DTOs.BookMarkDTOs.BookMarkResponseDTO;

namespace MediaService.Application.UseCase.V1.Queries.BookMark;
public sealed class GetAllPostsFromBookMarkQueryHandler : IQueryHandler<GetAllPostsFromBookMarkQuery, Success<IEnumerable<BookMarkResponse>>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.BookMark> BookMarkDbSet;
    private readonly IMongoCollection<Domain.Models.User> UserDbSet;

    public GetAllPostsFromBookMarkQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        BookMarkDbSet = Database.GetCollection<Domain.Models.BookMark>(typeof(Domain.Models.BookMark).Name);
        UserDbSet = Database.GetCollection<Domain.Models.User>(typeof(Domain.Models.User).Name);
    }

    public async Task<Result<Success<IEnumerable<BookMarkResponse>>>> Handle(GetAllPostsFromBookMarkQuery request, CancellationToken cancellationToken)
    {
        // Check User existed
        //var userFound = await UserDbSet.Find(x => x.Id == request.UserId).FirstOrDefaultAsync(cancellationToken) ?? throw new UserException.UserNotFoundException();

        // Find all posts from bookmark of user with join query
        var bookMarks = await GetBookMarksByUserIdWithJoinQueryAsync(request.UserId, cancellationToken);
        // Map List Bson Documents to List BookMark Response
        var bookMarkResponses = MapListBsonDocumentsToListBookMarksResponse(bookMarks);
        // Sort bookMark in CreatedDate DESC
        var result = bookMarkResponses.OrderByDescending(x => x.CreatedDate).ToList();
        // Return Result
        return Result.Success(new Success<IEnumerable<BookMarkResponse>>(BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Code, BookMarkMessage.GetAllPostsFromBookMarkSuccessfully.GetMessage().Message, result));
    }

    public async Task<IEnumerable<BsonDocument>> GetBookMarksByUserIdWithJoinQueryAsync(string userId, CancellationToken cancellationToken)
    {
        var documents = await BookMarkDbSet.Aggregate()
            .Match(x => x.UserId == userId)
            .Lookup(
                foreignCollectionName: "Post",
                localField: "post_id",
                foreignField: "_id",
                @as: "post"
            )
            .Unwind("post", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .Lookup(
                foreignCollectionName: "Category",
                localField: "post.category_id",
                foreignField: "_id",
                @as: "category"
            )
            .Unwind("category", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("post.category", "$category")))
            .Lookup(
                foreignCollectionName: "User",
                localField: "post.user_id",
                foreignField: "_id",
                @as: "user"
            )
            .Unwind("user", new AggregateUnwindOptions<BsonDocument>
            {
                PreserveNullAndEmptyArrays = true
            })
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("post.user", "$user")))
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "created_date", 1},
                { "post._id", 1 },
                { "post.title", 1 },
                { "post.image", 1 },
                { "post.created_date", 1 },
                { "post.category._id", 1 },
                { "post.category.name", 1 },
                { "post.category.image", 1 },
                { "post.user._id", 1 },
                { "post.user.full_name", 1 },
                { "post.user.public_url", 1 }
            })
            .ToListAsync(cancellationToken);
        return documents;
    }

    public IEnumerable<BookMarkResponse> MapListBsonDocumentsToListBookMarksResponse(IEnumerable<BsonDocument> documents)
    {
        var bookMarkResponses = documents.Select(bookMark => new BookMarkResponse(
            bookMark["_id"].AsObjectId.ToString(),
            bookMark["created_date"].ToUniversalTime(),
            new PostResponseDTO
            {
                Id = bookMark["post"]["_id"].AsObjectId.ToString(),
                Title = bookMark["post"]["title"].AsString,
                ImageUrl = bookMark["post"]["image"]["public_url"].AsString,
                CreatedDate = bookMark["post"]["created_date"].ToUniversalTime(),
                Category = new CategoryDTO
                {
                    Id = bookMark["post"]["category"]["_id"].AsObjectId.ToString(),
                    Name = bookMark["post"]["category"]["name"].AsString,
                    ImageUrl = bookMark["post"]["category"]["image"]["public_url"].AsString
                },
                User = new UserDTO
                {
                    Id = bookMark["post"]["user"]["_id"].AsString,
                    FullName = bookMark["post"]["user"]["full_name"].AsString,
                    ImageUrl = bookMark["post"]["user"]["public_url"]?.AsString ?? ""
                }
            }
            )).ToList();
        return bookMarkResponses;
    }
}
