using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetPostByIdQueryHandler(IMongoDbContext context, IPostRepository postRepository, IUnitOfWork unitOfWork) 
    : IQueryHandler<GetPostByIdQuery, Success<PostResponse>>
{
    public async Task<Result<Success<PostResponse>>> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await GetPostAsync(request.Id, cancellationToken) ?? throw new PostException.PostNotFoundException();
        await UpdateViewPost(request.Id, cancellationToken);
        return Result.Success(new Success<PostResponse>(
            PostMessage.GetPostByIdSuccessfully.GetMessage().Code,
            PostMessage.GetPostByIdSuccessfully.GetMessage().Message, result));
    }

    private async Task<PostResponse> GetPostAsync(string id, CancellationToken cancellationToken)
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
            }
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
        }
        catch (Exception ex)
        {
            await unitOfWork.AbortTransactionAsync();
            throw;
        }
    }
}
