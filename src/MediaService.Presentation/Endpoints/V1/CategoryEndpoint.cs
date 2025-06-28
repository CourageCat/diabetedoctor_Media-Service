using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Contract.Services.Post;
using MediaService.Presentation.Extensions;
using Microsoft.AspNetCore.Authorization;
using MongoDB.Bson;
namespace MediaService.Presentation.Endpoints.V1;
public static class CategoryEndpoint
{
    public const string ApiName = "categories";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapCategoryApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("", HandleCreateCategoryAsync);
        group.MapGet("", HandleGetAllCategoriesAsync);
        group.MapGet("{id}", HandleGetCategoryByIdAsync).RequireAuthorization();
        group.MapGet("/top-post", HandleGetTopPostCategoriesAsync).RequireAuthorization();
        //group.MapDelete("delete-category", HandleDeleteCategoryAsync);
        group.MapPut("", HandleUpdateCategoryAsync);
        return builder;
    }

    private static async Task<IResult> HandleCreateCategoryAsync(ISender sender,
        [FromForm] CreateCategoryCommand request)
    {
        var result = await sender.Send(request);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    private static async Task<IResult> HandleGetAllCategoriesAsync(ISender sender, IUserContext userContext)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllCategoriesQuery(userId));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetCategoryByIdAsync(ISender sender, [FromRoute] ObjectId id)
    {
        var result = await sender.Send(new GetCategoryByIdQuery(id));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleGetTopPostCategoriesAsync(ISender sender, IUserContext userContext, [AsParameters] GetTopPostCategoriesRequestDto request)
    {
        var userAddedToFavouriteId = userContext.UserId;
        var result = await sender.Send(new GetTopPostCategoriesQuery(userAddedToFavouriteId, request.NumberOfCategories));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleDeleteCategoryAsync(ISender sender, [FromQuery] ObjectId id)
    {
        var result = await sender.Send(new DeleteCategoryCommand(id));
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleUpdateCategoryAsync(ISender sender, [FromQuery] ObjectId id, [FromForm] UpdateCategoryRequestDto updateDto)
    {
        var updateCommand = new UpdateCategoryCommand(id, updateDto.Name, updateDto.Description, updateDto.Image);
        var result = await sender.Send(updateCommand);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}