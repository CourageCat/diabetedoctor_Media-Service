using MediaService.Contract.Common.Constant.SeedData;
using MediaService.Contract.DTOs.CategoryDTOs;
using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Category;
using Microsoft.AspNetCore.Authorization;
namespace MediaService.Presentation.Endpoints.V1;
public static class CategoryEndpoint
{
    public const string ApiName = "categories";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapCategoryApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("create-category", HandleCreateCategoryAsync);
        group.MapGet("get-all-categories", HandleGetAllCategoriesAsync);
        group.MapGet("get-category-by-id", HandleGetCategoryByIdAsync);
        //group.MapDelete("delete-category", HandleDeleteCategoryAsync);
        group.MapPut("update-category", HandleUpdateCategoryAsync);
        group.MapGet("get-all-categories-by-user", HandleGetAllCategoriesByUserAsync);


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
    private static async Task<IResult> HandleGetAllCategoriesAsync(ISender sender)
    {
        var result = await sender.Send(new GetAllCategoriesQuery());
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleGetCategoryByIdAsync(ISender sender, [FromQuery] string Id)
    {
        var result = await sender.Send(new GetCategoryByIdQuery(Id));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleDeleteCategoryAsync(ISender sender, [FromQuery] string Id)
    {
        var result = await sender.Send(new DeleteCategoryCommand(Id));
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }

    private static async Task<IResult> HandleUpdateCategoryAsync(ISender sender, [FromQuery] string Id, [FromForm] UpdateCategoryRequestDTO updateDTO)
    {
        var updateCommand = new UpdateCategoryCommand(Id, updateDTO.Name, updateDTO.Description, updateDTO.Image);
        var result = await sender.Send(updateCommand);
        if (result.IsFailure)
            return HandlerFailure(result);

        return Results.Ok(result);
    }
    [Authorize]
    private static async Task<IResult> HandleGetAllCategoriesByUserAsync(ISender sender, IUserContext userContext)
    {
        //var userId = MediaConstant.UserId;
        var userId = userContext.UserId;
        var result = await sender.Send(new GetAllCategoriesByUserQuery(userId));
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