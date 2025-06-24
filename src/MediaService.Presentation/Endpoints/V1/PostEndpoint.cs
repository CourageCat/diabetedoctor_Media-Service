using MediaService.Contract.Common;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.Post;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Bson;
using static MediaService.Contract.Services.Post.Filter;
namespace MediaService.Presentation.Endpoints.V1;

public static class PostEndpoint
{
    public const string ApiName = "posts";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapPostApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("", HandleCreatePostAsync);
        group.MapGet("", HandleGetAllPostsAsync).RequireAuthorization();
        group.MapGet("{id}", HandleGetPostByIdAsync).RequireAuthorization();
        group.MapGet("/top-view", HandleGetTopViewPostsAsync).RequireAuthorization();
        group.MapGet("/like", HandleGetAllLikePostsAsync).RequireAuthorization();
        group.MapGet("/bookmark", HandleGetAllPostsFromBookMarkAsync).RequireAuthorization();
        //group.MapDelete("delete-post", HandleDeleteCategoryAsync);
        //group.MapPut("update-post", HandleUpdateCategoryAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreatePostAsync(ISender sender, IUserContext userContext,
        [FromForm] CreatePostRequestDTO request)
    {
        //var userId = userContext.UserId;
        var userId = "019771dc-3121-7083-d53a-18c36efa3c82";
        var createCommand = new CreatePostCommand(request.Title, request.Content, request.ContentHtml, request.Thumbnail,  request.CategoryIds, request.Images, userId ?? "", request.DoctorId);
        var result = await sender.Send(createCommand);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetAllPostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsRequestDTO request,
    [AsParameters] QueryFilter filter)
    {
        var userBookMarkedId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, userBookMarkedId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortASC ?? false));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetPostByIdAsync(ISender sender, IUserContext userContext, [FromRoute] ObjectId Id)
    {
        var userBookMarkedId = userContext.UserId;
        var result = await sender.Send(new GetPostByIdQuery(Id, userBookMarkedId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetTopViewPostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetTopViewPostsRequestDTO request)
    {
        var userBookMarkedId = userContext.UserId;
        var result = await sender.Send(new GetTopViewPostsQuery(userBookMarkedId, request.NumberOfPosts, request.NumberOfDays));
        if (result.IsFailure)
            return HandlerFailure(result);
        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetAllLikePostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsRequestDTO request,
    [AsParameters] QueryFilter filter)
    {
        var userId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllLikePostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortASC ?? false));
        if (result.IsFailure)
            return HandlerFailure(result);
        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetAllPostsFromBookMarkAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsRequestDTO request,
    [AsParameters] QueryFilter filter)
    {
        var userId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsFromBookMarkQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortASC ?? false));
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