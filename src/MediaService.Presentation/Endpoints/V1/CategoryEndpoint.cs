using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.DTOs.PostDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using MediaService.Contract.Services.Post;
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
        group.MapGet("", HandleGetAllCategoriesAsync).RequireAuthorization();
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
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    private static async Task<IResult> HandleGetAllCategoriesAsync(ISender sender, IUserContext userContext)
    {
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllCategoriesQuery(userId));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetCategoryByIdAsync(ISender sender, [FromRoute] ObjectId Id)
    {
        var result = await sender.Send(new GetCategoryByIdQuery(Id));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetTopPostCategoriesAsync(ISender sender, IUserContext userContext, [AsParameters] GetTopPostCategoriesRequestDTO request)
    {
        var userAddedToFavouriteId = userContext.UserId;
        var result = await sender.Send(new GetTopPostCategoriesQuery(userAddedToFavouriteId, request.NumberOfCategories));
        if (result.IsFailure)
            return HandlerFailure(result);
        return Results.Ok(result);
    }

    private static async Task<IResult> HandleDeleteCategoryAsync(ISender sender, [FromQuery] ObjectId Id)
    {
        var result = await sender.Send(new DeleteCategoryCommand(Id));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleUpdateCategoryAsync(ISender sender, [FromQuery] ObjectId Id, [FromForm] UpdateCategoryRequestDTO updateDTO)
    {
        var updateCommand = new UpdateCategoryCommand(Id, updateDTO.Name, updateDTO.Description, updateDTO.Image);
        var result = await sender.Send(updateCommand);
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