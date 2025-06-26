using MediaService.Contract.Services.Media;
using MediaService.Presentation.Extensions;
using MongoDB.Bson;

namespace MediaService.Presentation.Endpoints.V1;
public static class MediaEndpoint
{
    public const string ApiName = "media";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapMediaApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("", HandleUploadImageAsync);
        group.MapPost("/many", HandleUploadImagesAsync);
        group.MapDelete("/{imageId}", HandleDeleteImageAsync);
        group.MapDelete("/many", HandleDeleteImagesAsync);

        return builder;
    }
    private static async Task<IResult> HandleUploadImageAsync(ISender sender,
        [FromForm] UploadImageCommand request)
    {
        var result = await sender.Send(request);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }

    private static async Task<IResult> HandleUploadImagesAsync(ISender sender,
        [FromForm] UploadImagesCommand request)
    {
        var result = await sender.Send(request);
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleDeleteImageAsync(ISender sender,
        [FromRoute] ObjectId imageId)
    {
        var result = await sender.Send(new DeleteImageCommand{ImageId = imageId});
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleDeleteImagesAsync(ISender sender,
        [FromBody] List<string> imageIds)
    {
        var result = await sender.Send(new DeleteImagesCommand{ImageIds = imageIds});
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}