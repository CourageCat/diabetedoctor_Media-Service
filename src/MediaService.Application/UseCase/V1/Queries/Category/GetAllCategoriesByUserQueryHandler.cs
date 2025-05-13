using MediaService.Contract.Services.Category;
using MediaService.Persistence;
using MongoDB.Bson;
using MongoDB.Driver;
using System.Data.Entity;
using MediaService.Domain.Abstractions;
using MediaService.Domain.Models;
using MediaService.Domain.ValueObjects;

namespace MediaService.Application.UseCase.V1.Queries.Category;
public sealed class GetAllCategoriesByUserQueryHandler(IMongoDbContext context) : IQueryHandler<GetAllCategoriesByUserQuery, Success<IEnumerable<CategoryResponse>>>
{
    
    public async Task<Result<Success<IEnumerable<CategoryResponse>>>> Handle(GetAllCategoriesByUserQuery request, CancellationToken cancellationToken)
    {
        var categoryProjection = new BsonDocument()
        {
            { "_id", 1 },
            { "name", 1 },
            { "image_url", "$image.public_url" },
            { "created_date", 1 },
            { "is_added_to_favourite", "$is_added_to_favourite" }
        };
        var result = await context.Categories.Aggregate()
            .Sort(Builders<Domain.Models.Category>.Sort.Descending(category => category.CreatedDate))
            // Check if User has Add Category To Favourite or not
            .AppendStage<BsonDocument>(new BsonDocument("$lookup", new BsonDocument
            {
                { "from", "FavouriteCategory" },
                { "let", new BsonDocument
                    {
                    { "categoryId", "$_id" },
                        { "userId", request.UserId }
                    }
                },
                { "pipeline", new BsonArray
                    {
                        new BsonDocument("$match", new BsonDocument("$expr",
                            new BsonDocument("$and", new BsonArray
                            {
                                new BsonDocument("$eq", new BsonArray { "$category_id", "$$categoryId" }),
                                new BsonDocument("$eq", new BsonArray { "$user_id._id", "$$userId" })
                            })
                        ))
                    }
                },
                { "as", "favouriteCategory" }
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$addFields",
                new BsonDocument("is_added_to_favourite",
                    new BsonDocument("$gt", new BsonArray
                        { new BsonDocument("$size", "$favouriteCategory"),0 }
                    )
                )
            ))
            .Project(categoryProjection)
            .As<CategoryResponse>()
            .ToListAsync(cancellationToken);
        return Result.Success(new Success<IEnumerable<CategoryResponse>>(
            CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Code,
            CategoryMessage.GetAllCategoriesSuccessfully.GetMessage().Message, result));
    }
}
