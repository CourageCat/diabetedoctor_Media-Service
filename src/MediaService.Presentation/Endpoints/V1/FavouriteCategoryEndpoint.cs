using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.FavouriteCategory;
using MediaService.Presentation.Extensions;
using MongoDB.Bson;
namespace MediaService.Presentation.Endpoints.V1;
public static class FavouriteCategoryEndpoint
{
    public const string ApiName = "favourite_categories";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapFavouriteCategoryApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("", HandleUpdateFavouriteCategoryAsync).RequireAuthorization();
        group.MapGet("", HandleGetAllPostsFromFavouriteCategoryAsync).RequireAuthorization();
        return builder;
    }

    private static async Task<IResult> HandleUpdateFavouriteCategoryAsync(ISender sender, IUserContext userContext,
        [FromBody] List<ObjectId> categoryIds)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new UpdateFavouriteCategoryCommand(categoryIds, userId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetAllPostsFromFavouriteCategoryAsync(ISender sender, IUserContext userContext)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllPostsFromFavouriteCategoryQuery(userId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
}