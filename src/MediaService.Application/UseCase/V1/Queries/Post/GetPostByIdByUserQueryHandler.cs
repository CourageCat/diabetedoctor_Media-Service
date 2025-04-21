using MediaService.Contract.Services.Category;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Persistence;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity.Core.Common.CommandTrees;
using System.Reflection.Metadata;
using static MediaService.Contract.DTOs.PostDTOs.PostResponseDTO;

namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetPostByIdByUserQueryHandler : IQueryHandler<GetPostByIdByUserQuery, Success<PostResponse>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Post> DbSet;
    public GetPostByIdByUserQueryHandler(MongoDbContext context)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Post>(typeof(Domain.Models.Post).Name);
    }

    public async Task<Result<Success<PostResponse>>> Handle(GetPostByIdByUserQuery request, CancellationToken cancellationToken)
    {
        // Check Post existed and join query
        var document = await GetPostWithFilterAndJoinQueryAsync(request.Id, request.UserId, cancellationToken) ?? throw new PostException.PostNotFoundException();
        // Map BsonDocument to PostResponse
        var result = MapBsonDocumentToPostResponse(document);
        // Mapping Post Model to Post Response
        return Result.Success(new Success<PostResponse>(PostMessage.GetPostByIdSuccessfully.GetMessage().Code, PostMessage.GetPostByIdSuccessfully.GetMessage().Message, result));
    }

    public async Task<BsonDocument> GetPostWithFilterAndJoinQueryAsync(string id, string userId, CancellationToken cancellationToken)
    {
        var document = await DbSet.Aggregate()
            // Filter
            .Match(x => x.Id.ToString() == id)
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
                        { "userId", userId }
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
                { "content", 1 },
                {"references", 1 },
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
            .FirstOrDefaultAsync(cancellationToken);
        return document;
    }

    public PostResponse MapBsonDocumentToPostResponse(BsonDocument document)
    {
        var postResponse = new PostResponse(
            document["_id"].AsObjectId.ToString(),
            document["title"].AsString,
            document["content"].AsString,
            document["image"]["public_url"].AsString,
        // Safely map references to List<string>
            document.Contains("references") && document["references"].IsBsonArray
            ? document["references"].AsBsonArray.Select(r => r.AsString).ToList()
            : new List<string>(),
            document["created_date"].ToUniversalTime(),
            new CategoryDTO
            {
                Id = document["category"]?["_id"]?.AsObjectId.ToString() ?? "",
                Name = document["category"]?["name"]?.AsString ?? "",
                ImageUrl = document["category"]?["image"]?["public_url"]?.AsString ?? ""
            },
            new UserDTO
            {
                Id = document["user"]?["_id"]?.AsString ?? "",
                FullName = document["user"]?["full_name"]?.AsString ?? "",
                ImageUrl = document["user"]?["public_url"]?.AsString ?? ""
            },
            document["is_bookmarked"].AsBoolean
        );
        return postResponse;
    }
}
