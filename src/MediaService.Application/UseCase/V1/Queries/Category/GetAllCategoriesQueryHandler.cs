using MediaService.Contract.Services.Category;

using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;

namespace MediaService.Application.UseCase.V1.Queries.Category;

public sealed class GetAllCategoriesQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllCategoriesQuery, Success<IEnumerable<CategoryResponse>>>
{
    public async Task<Result<Success<IEnumerable<CategoryResponse>>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categoryProjection = new BsonDocument()
        {
            { "_id", 1 },
            { "name", 1 },
            { "image_url", "$image.public_url" },
            { "created_date", 1 },
        };
        var result = await context.Categories.Aggregate()
            .Sort(Builders<Domain.Models.Category>.Sort.Descending(c => c.CreatedDate))
            .Project(categoryProjection)
            .As<CategoryResponse>()
            .ToListAsync(cancellationToken);
        return Result.Success(new Success<IEnumerable<CategoryResponse>>(
            CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code,
            CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }
}
