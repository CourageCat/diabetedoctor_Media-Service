using MediaService.Contract.Services.Post;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Abstractions.Repositories;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Post;
public sealed class GetPostByIdQueryHandler : IQueryHandler<GetPostByIdQuery, Success<PostResponse>>
{
    protected readonly IMongoDatabase Database;
    private readonly IMongoCollection<Domain.Models.Post> DbSet;
    private readonly IPostRepository _postRepository;
    private readonly IUnitOfWork _unitOfWork;
    public GetPostByIdQueryHandler(MongoDbContext context, IPostRepository postRepository, IUnitOfWork unitOfWork)
    {
        Database = context.Database;
        DbSet = Database.GetCollection<Domain.Models.Post>(typeof(Domain.Models.Post).Name);
        _postRepository = postRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<Success<PostResponse>>> Handle(GetPostByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await GetPostAsync(request.Id, cancellationToken) ?? throw new PostException.PostNotFoundException();
        // Update View for Post
        var postFound = await _postRepository.FindSingleAsync(post => post.Id == ObjectId.Parse(request.Id), cancellationToken);
        postFound.UpdateViewPost();
        await _unitOfWork.StartTransactionAsync();
        try
        {
            await _postRepository.UpdateAsync(_unitOfWork.ClientSession, postFound.Id, postFound, cancellationToken);
            await _unitOfWork.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _unitOfWork.AbortTransactionAsync();
            throw;
        }
        return Result.Success(new Success<PostResponse>(PostMessage.GetPostByIdSuccessfully.GetMessage().Code, PostMessage.GetPostByIdSuccessfully.GetMessage().Message, result));
    }

    public async Task<PostResponse> GetPostAsync(string id, CancellationToken cancellationToken)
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
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("category.image_url", "$category.image.public_url")))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields", new BsonDocument("user._id", "$user.user_id._id")))
            // Select fields
            .Project(new BsonDocument
            {
                { "_id", 1 },
                { "title", 1 },
                { "content", 1 },
                { "content_html", 1 },
                { "references", 1 },
                { "image_url", 1 },
                { "created_date", 1 },
                { "view", 1 },
                { "category._id", 1 },
                { "category.name", 1 },
                { "category.image_url", 1 },
                { "user._id", 1 },
                { "user.full_name", 1 },
                { "user.public_url", 1 }
            })
            .As<PostResponse>()
            .FirstOrDefaultAsync(cancellationToken);
        return document;
    }
}
