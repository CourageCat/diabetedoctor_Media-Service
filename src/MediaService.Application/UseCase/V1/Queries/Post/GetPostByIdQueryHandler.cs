using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Domain.Models;
using MediaService.Domain.ValueObjects;
using MediaService.Persistence;
using MediatR;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetPostByIdQueryHandler(IMongoDbContext context, IPostRepository postRepository, IUnitOfWork unitOfWork, IPublisher _publisher) 
    : IQueryHandler<GetPostByIdQuery, Success<PostResponse>>
{
    public async Task<Result<Success<PostResponse>>> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await GetPostAsync(request.Id, request.UserId, cancellationToken) ?? throw new PostException.PostNotFoundException();
        await UpdateViewPost(request.Id, cancellationToken);
        return Result.Success(new Success<PostResponse>(
            PostMessage.GetPostByIdSuccessfully.GetMessage().Code,
            PostMessage.GetPostByIdSuccessfully.GetMessage().Message, result));
    }

    private async Task<PostResponse> GetPostAsync(string id, string? userId, CancellationToken cancellationToken)
    {
        var postProjection = new BsonDocument()
        {
            { "_id", 1 },
            { "title", 1 },
            { "content", 1 },
            { "content_html", 1 },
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
        var document = await context.Posts.Aggregate()
            // Filter
            .Match(x => x.Id == ObjectId.Parse(id))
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
                        { "userId", userId != null ? userId : "" }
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
                        { new BsonDocument("$size", "$bookmark"),0 }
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
            .FirstOrDefaultAsync(cancellationToken);
        return document;
    }

    private async Task UpdateViewPost(string id, CancellationToken cancellationToken)
    {
        // Update View for Post
        var postFound = await postRepository.FindSingleAsync(post => post.Id == ObjectId.Parse(id), cancellationToken) ?? throw new PostException.PostNotFoundException();
        postFound.UpdateViewPost();
        await unitOfWork.StartTransactionAsync();
        try
        {
            await postRepository.UpdateAsync(unitOfWork.ClientSession, postFound.Id, postFound, cancellationToken);
            await unitOfWork.CommitTransactionAsync();
            await PublishPostUpdateViewEvent(postFound.Id);
        }
        catch (Exception ex)
        {
            await unitOfWork.AbortTransactionAsync();
            throw;
        }
    }

    private async Task PublishPostUpdateViewEvent(ObjectId id)
    {
        // Send Event
        var postUpdateViewEvent = new PostUpdateViewEvent(id.ToString());
        await _publisher.Publish(postUpdateViewEvent);
    }
}
