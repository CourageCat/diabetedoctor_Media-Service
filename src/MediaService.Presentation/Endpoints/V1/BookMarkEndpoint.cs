using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.Category;
using MediaService.Contract.Services.Post;
using MediatR;
using static MediaService.Contract.Services.Post.Filter;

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

    private static async Task<IResult> HandleUpdateBookMarkAsync(ISender sender,
        [FromQuery] string postId)
    {
        var userId = "eb5a1c5e-ebaa-4a50-90cb-3b9dfc4afde4";
        var result = await sender.Send(new UpdateBookMarkCommand(postId, userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleRemoveAllPostsFromBookMarkAsync(ISender sender)
    {
        var userId = "eb5a1c5e-ebaa-4a50-90cb-3b9dfc4afde4";
        var result = await sender.Send(new RemoveAllPostsFromBookMarkCommand(userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetAllPostsFromBookMarkAsync(ISender sender)
    {
        var userId = "eb5a1c5e-ebaa-4a50-90cb-3b9dfc4afde4";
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