using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Services.Category;
using MediaService.Contract.Services.Post;
using MediatR;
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

        group.MapPost("create-post", HandleCreatePostAsync);
        group.MapGet("get-all-posts", HandleGetAllPostsAsync);
        group.MapGet("get-post-by-id", HandleGetPostByIdAsync);
        group.MapGet("get-all-posts-by-user", HandleGetAllPostsByUserAsync);
        group.MapGet("get-post-by-id-by-user", HandleGetPostByIdByUserAsync);
        //group.MapDelete("delete-post", HandleDeleteCategoryAsync);
        //group.MapPut("update-post", HandleUpdateCategoryAsync);

        return builder;
    }

    private static async Task<IResult> HandleCreatePostAsync(ISender sender,
        [FromForm] CreatePostRequestDTO request)
    {
        string userId = "54dad456-9625-4fe0-97e6-737c01c6de8e";
        var createCommand = new CreatePostCommand(request.Title, request.Content, request.Image, request.References, request.CategoryId, userId);
        var result = await sender.Send(createCommand);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetAllPostsAsync(ISender sender, [AsParameters] GetAllPostsRequestDTO request,
    [FromQuery] int pageIndex = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] SortType sortType = SortType.CreatedDate,
    [FromQuery] bool isSortASC = false,
    [FromQuery] string[] selectedColumns = null)
    {
        var filterParams = new PostFilter(request.Title, request.Content, request.CategoryId, request.UserCreatedId ,null);
        var result = await sender.Send(new GetAllPostsQuery(pageIndex, pageSize, filterParams, sortType, isSortASC, selectedColumns));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetPostByIdAsync(ISender sender, [FromQuery] string Id)
    {
        var result = await sender.Send(new GetPostByIdQuery(Id));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetAllPostsByUserAsync(ISender sender, [AsParameters] GetAllPostsRequestDTO request,
    [FromQuery] int pageIndex = 1,
    [FromQuery] int pageSize = 10,
    [FromQuery] SortType sortType = SortType.CreatedDate,
    [FromQuery] bool isSortASC = false,
    [FromQuery] string[] selectedColumns = null)
    {
        var userBookMarkedId = "eb5a1c5e-ebaa-4a50-90cb-3b9dfc4afde4";
        var filterParams = new PostFilter(request.Title, request.Content, request.CategoryId, request.UserCreatedId, userBookMarkedId);
        var result = await sender.Send(new GetAllPostsByUserQuery(pageIndex, pageSize, filterParams, sortType, isSortASC, selectedColumns));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetPostByIdByUserAsync(ISender sender, [FromQuery] string Id)
    {
        var userId = "eb5a1c5e-ebaa-4a50-90cb-3b9dfc4afde4";
        var result = await sender.Send(new GetPostByIdByUserQuery(Id, userId));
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