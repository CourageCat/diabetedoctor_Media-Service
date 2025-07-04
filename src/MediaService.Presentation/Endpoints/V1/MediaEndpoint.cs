using MediaService.Contract.Attributes;
using MediaService.Contract.DTOs.MediaDTOs;
using MediaService.Contract.Infrastructure.Services;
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

        group.MapPost("", HandleUploadImagesAsync).WithMetadata(new RequireRolesAttribute("Patient"));
        group.MapDelete("/many", HandleDeleteImagesAsync);

        return builder;
    }
    private static async Task<IResult> HandleUploadImagesAsync(ISender sender, IUserContext context,
        [FromForm] UploadImagesRequestDTO request)
    {
        var userId = context.UserId;
        var result = await sender.Send(new UploadImagesCommand{Images = request.Images, UploadedBy = userId ?? ""});
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
    
    private static async Task<IResult> HandleDeleteImagesAsync(ISender sender,
        [FromBody] List<string> imageIds)
    {
        var result = await sender.Send(new DeleteImagesCommand{ImageIds = imageIds});
        return result.IsSuccess ? Results.Ok(result.Value) : result.HandlerFailure();
    }
}