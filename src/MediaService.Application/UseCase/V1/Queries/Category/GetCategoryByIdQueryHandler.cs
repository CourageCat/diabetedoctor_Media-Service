using MediaService.Contract.Services.Category;
using MediaService.Domain.Abstractions;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Category;

public sealed class GetCategoryByIdQueryHandler(IMongoDbContext context) : IQueryHandler<GetCategoryByIdQuery, Success<CategoryResponse>>
{
    public async Task<Result<Success<CategoryResponse>>> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await GetCategorieAsync(request.Id, cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        return Result.Success(new Success<CategoryResponse>(CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Code, CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Message, result));
    }

    public async Task<CategoryResponse> GetCategorieAsync(string id, CancellationToken cancellationToken)
    {
        var documents = await context.Categories.Aggregate()
            .Match(c => c.Id == ObjectId.Parse(id))
            .AppendStage<CategoryResponse>(new BsonDocument("$addFields", new BsonDocument("image_url", "$image.public_url")))
            .Sort(Builders<CategoryResponse>.Sort.Descending(c => c.CreatedDate))
            .As<CategoryResponse>()
            .FirstOrDefaultAsync(cancellationToken);
        return documents;
    }
}
