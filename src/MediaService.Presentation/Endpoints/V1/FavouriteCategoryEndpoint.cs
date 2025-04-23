using MediaService.Contract.Common.Constant.SeedData;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.FavouriteCategory;
using Microsoft.AspNetCore.Authorization;
namespace MediaService.Presentation.Endpoints.V1;
public static class FavouriteCategoryEndpoint
{
    public const string ApiName = "favourite_categories";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapFavouriteCategoryApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("update-favourite-category", HandleUpdateFavouriteCategoryAsync);
        group.MapGet("get-all-posts-from-favourite-category", HandleGetAllPostsFromFavouriteCategoryAsync);
        return builder;
    }

    [Authorize]
    private static async Task<IResult> HandleUpdateFavouriteCategoryAsync(ISender sender, IUserContext userContext,
        [FromBody] List<string> categoryIds)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new UpdateFavouriteCategoryCommand(categoryIds, userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    [Authorize]
    private static async Task<IResult> HandleGetAllPostsFromFavouriteCategoryAsync(ISender sender, IUserContext userContext)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllPostsFromFavouriteCategoryQuery(userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static IResult HandlerFailure(Result result) =>
        result switch
        {
            { IsSuccess: true } => throw new InvalidOperationException(),
            IValidationResult validationResult =>
                Results.BadRequest(
                    CreateProblemDetails(
                        "Validation Error", StatusCodes.Status400BadRequest,
                        result.Error,
                        validationResult.Errors)),
            _ =>
                Results.BadRequest(
                    CreateProblemDetails(
                        "Bab Request", StatusCodes.Status400BadRequest,
                        result.Error))
        };

    private static ProblemDetails CreateProblemDetails(
        string title,
        int status,
        Error error,
        Error[]? errors = null) =>
        new()
        {
            Title = title,
            Type = error.Code,
            Detail = error.Message,
            Status = status,
            Extensions = { { nameof(errors), errors } }
        };

}