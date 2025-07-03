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
using MediaService.Contract.Attributes;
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

        group.MapPost("/draft", HandleCreateDraftPostAsync);
        group.MapPut("/draft/{id}", HandleUpdateDraftPostAsync);
        group.MapPut("{id}", HandleCreatePostAsync);
        group.MapPut("/review/{id}", HandleReviewPostAsync);
        group.MapDelete("{id}", HandleDeletePostAsync);
        group.MapGet("", HandleGetAllPostsAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        group.MapGet("/system", HandleGetAllPostsBySystemAsync);
        group.MapGet("{id}", HandleGetPostByIdAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        group.MapGet("/system/{id}", HandleGetPostByIdBySystemAsync);
        group.MapGet("/top-view", HandleGetTopViewPostsAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        group.MapGet("/like", HandleGetAllLikePostsAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        group.MapGet("/bookmark", HandleGetAllPostsFromBookMarkAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        //group.MapDelete("delete-post", HandleDeleteCategoryAsync);
        //group.MapPut("update-post", HandleUpdateCategoryAsync);

        return builder;
    }
    private static async Task<IResult> HandleCreateDraftPostAsync(ISender sender, HttpContext context)
    {
        //var userLikedId = context.Request.Headers["X-User-Id"].ToString();
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var createCommand = new CreateDraftPostCommand(userId ?? "");
        var result = await sender.Send(createCommand);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleUpdateDraftPostAsync(ISender sender, HttpContext context, ObjectId id, [FromForm]UpdateDraftPostRequestDto request)
    {
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var updateCommand = new UpdateDraftPostCommand(id, request.Content, request.ContentHtml, userId ?? "", request.Images);
        var result = await sender.Send(updateCommand);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleCreatePostAsync(ISender sender, HttpContext context, ObjectId id, [FromForm]CreatePostRequestDto request)
    {
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var updateCommand = new CreatePostCommand(id, request.Title, request.Content, request.ContentHtml, request.Thumbnail,  request.CategoryIds, request.Images, userId ?? "", request.DoctorId);
        var result = await sender.Send(updateCommand);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleReviewPostAsync(ISender sender, HttpContext context, ObjectId id, [FromBody] ReviewPostRequestDto request)
    {
        var result = await sender.Send(new ReviewPostCommand(id, request.IsApproved, request.ReasonRejected));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleDeletePostAsync(ISender sender, HttpContext context, ObjectId id)
    {
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var result = await sender.Send(new DeletePostCommand(id, userId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleGetAllPostsAsync(ISender sender, HttpContext context, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userBookMarkedId = context.Request.Headers["X-User-Id"].ToString();
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userBookMarkedId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleGetAllPostsBySystemAsync(ISender sender, HttpContext context, [AsParameters] GetAllPostsBySystemRequestDto request,
        [AsParameters] QueryPageIndex filter)
    {
        //var userId = context.Request.Headers["X-User-Id"].ToString();
        var userId = "83f040ab-1d35-42a1-b081-0df2b660eba6";
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, request.Status, null, request.IsAdmin ? request.ModeratorId : userId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsBySystemQuery(filter.PageIndex ?? 1, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetPostByIdAsync(ISender sender, HttpContext context, ObjectId id)
    {
        var userBookMarkedId = context.Request.Headers["X-User-Id"].ToString();
        var result = await sender.Send(new GetPostByIdQuery(id, userBookMarkedId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleGetPostByIdBySystemAsync(ISender sender, HttpContext context, ObjectId id)
    {
        var result = await sender.Send(new GetPostByIdBySystemQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetTopViewPostsAsync(ISender sender, HttpContext context, [AsParameters] GetTopViewPostsRequestDto request)
    {
        var userBookMarkedId = context.Request.Headers["X-User-Id"].ToString();
        var result = await sender.Send(new GetTopViewPostsQuery(userBookMarkedId, request.NumberOfPosts, request.NumberOfDays));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();

    }

    private static async Task<IResult> HandleGetAllLikePostsAsync(ISender sender, HttpContext context, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllLikePostsQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetAllPostsFromBookMarkAsync(ISender sender, HttpContext context, [AsParameters] GetAllPostsByUserRequestDto request,
    [AsParameters] QueryFilter filter)
    {
        var userId = context.Request.Headers["X-User-Id"].ToString();
        var filterParams = new PostFilter(request.SearchContent, request.CategoryIds, Status.Approved, userId, request.ModeratorId, request.DoctorId);
        var result = await sender.Send(new GetAllPostsFromBookMarkQuery(filter.Cursor, filter.PageSize ?? 10, filterParams, filter.SortType ?? "createdDate", filter.IsSortAsc ?? false));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}