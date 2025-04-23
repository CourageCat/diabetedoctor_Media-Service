using MediaService.Contract.Common.Constant.SeedData;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.BookMark;
using Microsoft.AspNetCore.Authorization;
namespace MediaService.Presentation.Endpoints.V1;
public static class BookMarkEndpoint
{
    public const string ApiName = "bookmarks";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapBookMarkApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("update-bookmark", HandleUpdateBookMarkAsync);
        group.MapDelete("remove-all-from-bookmark", HandleRemoveAllPostsFromBookMarkAsync);
        group.MapGet("get-all-posts-from-bookmark", HandleGetAllPostsFromBookMarkAsync);

        return builder;
    }
    [Authorize]
    private static async Task<IResult> HandleUpdateBookMarkAsync(ISender sender, IUserContext userContext,
        [FromQuery] string postId)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new UpdateBookMarkCommand(postId, userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    [Authorize]
    private static async Task<IResult> HandleRemoveAllPostsFromBookMarkAsync(ISender sender, IUserContext userContext)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new RemoveAllPostsFromBookMarkCommand(userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    [Authorize]
    private static async Task<IResult> HandleGetAllPostsFromBookMarkAsync(ISender sender, IUserContext userContext)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllPostsFromBookMarkQuery(userId));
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