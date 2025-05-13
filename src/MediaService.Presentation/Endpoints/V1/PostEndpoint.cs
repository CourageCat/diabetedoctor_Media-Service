using MediaService.Contract.Common.Constant.SeedData;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Post;
using Microsoft.AspNetCore.Authorization;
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

        group.MapPost("", HandleCreatePostAsync).RequireAuthorization();
        group.MapGet("", HandleGetAllPostsAsync);
        group.MapGet("{id}", HandleGetPostByIdAsync);
        group.MapGet("/top-view", HandleGetTopViewPostsAsync);
        //group.MapDelete("delete-post", HandleDeleteCategoryAsync);
        //group.MapPut("update-post", HandleUpdateCategoryAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreatePostAsync(ISender sender, IUserContext userContext,
        [FromForm] CreatePostRequestDTO request)
    {
        var userId = userContext.UserId;
        var createCommand = new CreatePostCommand(request.Title, request.Content, request.ContentHtml, request.Image, request.References, request.CategoryId, userId);
        var result = await sender.Send(createCommand);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetAllPostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsRequestDTO request,
    [FromQuery] int PageIndex = 1,
    [FromQuery] int PageSize = 10,
    [FromQuery] string SortType = "CreatedDate",
    [FromQuery] bool IsSortASC = false,
    [FromQuery] string[] SelectedColumns = null)
    {
        var userBookMarkedId = userContext.UserId;
        var filterParams = new PostFilter(request.Title, request.Content, request.CategoryId, request.UserCreatedId , userBookMarkedId);
        var result = await sender.Send(new GetAllPostsQuery(PageIndex, PageSize, filterParams, SortType, IsSortASC, SelectedColumns));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetPostByIdAsync(ISender sender, IUserContext userContext, [FromRoute] string Id)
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