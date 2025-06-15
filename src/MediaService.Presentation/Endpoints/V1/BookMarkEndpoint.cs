using MediaService.Contract.Common;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.Post;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Bson;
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

        group.MapPost("{postId}", HandleUpdateBookMarkAsync).RequireAuthorization();
        group.MapDelete("", HandleRemoveAllPostsFromBookMarkAsync).RequireAuthorization();
        return builder;
    }
    private static async Task<IResult> HandleUpdateBookMarkAsync(ISender sender, IUserContext userContext,
        [FromRoute] ObjectId postId)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new UpdateBookMarkCommand(postId, userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleRemoveAllPostsFromBookMarkAsync(ISender sender, IUserContext userContext)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new RemoveAllPostsFromBookMarkCommand(userId));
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
            Detail = (string)error.Message,
            Status = status,
            Extensions = { { nameof(errors), errors } }
        };

}