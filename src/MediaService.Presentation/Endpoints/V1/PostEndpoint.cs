using MediaService.Contract.Common;
using MediaService.Contract.Common.Filters;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.DTOs.PostDTOs.GetAllPostsRequestDTO;
using MediaService.Contract.Enumarations.Post;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.BookMark;
using MediaService.Contract.Services.Post;
using MediaService.Presentation.Extensions;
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
        group.MapPut("/publish/{id}", HandlePublishPostAsync);
        group.MapPut("/review/{id}", HandleReviewPostAsync);
        group.MapGet("", HandleGetAllPostsAsync).RequireAuthorization();
        group.MapGet("/system", HandleGetAllPostsBySystemAsync);
        group.MapGet("{id}", HandleGetPostByIdAsync).RequireAuthorization();
        group.MapGet("/system/{id}", HandleGetPostByIdBySystemAsync);
        group.MapGet("/top-view", HandleGetTopViewPostsAsync).RequireAuthorization();
        group.MapGet("/like", HandleGetAllLikePostsAsync).RequireAuthorization();
        group.MapGet("/bookmark", HandleGetAllPostsFromBookMarkAsync).RequireAuthorization();
        //group.MapDelete("delete-post", HandleDeleteCategoryAsync);
        //group.MapPut("update-post", HandleUpdateCategoryAsync);

        return builder;
    }
    private static async Task<IResult> HandleCreatePostAsync(ISender sender, IUserContext userContext,
        [FromForm] CreatePostRequestDto request)
    {
        //var userId = userContext.UserId;
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var createCommand = new CreatePostCommand(request.Title, request.Content, request.ContentHtml, request.Thumbnail,  request.CategoryIds, request.Images, userId ?? "", request.DoctorId, request.IsDraft);
        var result = await sender.Send(createCommand);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandlePublishPostAsync(ISender sender, IUserContext userContext, ObjectId id)
    {
        var result = await sender.Send(new PublishPostCommand(id));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleReviewPostAsync(ISender sender, IUserContext userContext, ObjectId id, [FromBody] ReviewPostRequestDto request)
    {
        var result = await sender.Send(new ReviewPostCommand(id, request.IsApproved, request.ReasonRejected));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleGetAllPostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userBookMarkedId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userBookMarkedId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetAllPostsBySystemAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsBySystemRequestDto request,
        [AsParameters] QueryPageIndex filter)
    {
        //var userId = userContext.UserId;
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, request.Status, null, request.IsAdmin ? request.ModeratorId : userId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsBySystemQuery(filter.PageIndex ?? 1, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetPostByIdAsync(ISender sender, IUserContext userContext, ObjectId id)
    {
        var userBookMarkedId = userContext.UserId;
        var result = await sender.Send(new GetPostByIdQuery(id, userBookMarkedId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleGetPostByIdBySystemAsync(ISender sender, IUserContext userContext, ObjectId id)
    {
        var result = await sender.Send(new GetPostByIdBySystemQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetTopViewPostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetTopViewPostsRequestDto request)
    {
        var userBookMarkedId = userContext.UserId;
        var result = await sender.Send(new GetTopViewPostsQuery(userBookMarkedId, request.NumberOfPosts, request.NumberOfDays));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();

    }

    private static async Task<IResult> HandleGetAllLikePostsAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllLikePostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetAllPostsFromBookMarkAsync(ISender sender, IUserContext userContext, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userId = userContext.UserId;
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsFromBookMarkQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}