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
        var categoryProjection = new BsonDocument()
        {
            { "_id", 1 },
            { "name", 1 },
            { "description", 1 },
            { "image_url", "$image.public_url" },
            { "created_date", 1 },
        };
        var result = await context.Categories.Aggregate()
            .Match(c => c.Id == ObjectId.Parse(request.Id))
            .Sort(Builders<Domain.Models.Category>.Sort.Descending(c => c.CreatedDate))
            .As<CategoryResponse>()
            .FirstOrDefaultAsync(cancellationToken) ?? throw new CategoryException.CategoryNotFoundException();
        return Result.Success(new Success<CategoryResponse>(
            CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Code,
            CategoryMessage.GetCategoryByIdSuccessfully.GetMessage().Message, result));
    }
}
