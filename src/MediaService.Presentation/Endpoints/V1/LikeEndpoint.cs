using MediaService.Contract.Infrastructure.Services;
using MediaService.Contract.Services.Like;
using MongoDB.Bson;
namespace MediaService.Presentation.Endpoints.V1;
public static class LikeEndpoint
{
    public const string ApiName = "likes";
    private const string BaseUrl = $"/api/v{{version:apiVersion}}/{ApiName}";

    public static IVersionedEndpointRouteBuilder MapLikeApiV1(this IVersionedEndpointRouteBuilder builder)
    {
        var group = builder.MapGroup(BaseUrl).HasApiVersion(1);
        group.DisableAntiforgery();

        group.MapPost("{postId}", HandleLikePostAsync).RequireAuthorization();
        return builder;
    }
    private static async Task<IResult> HandleLikePostAsync(ISender sender, IUserContext userContext, [FromRoute] ObjectId postId)
    {
        var userBookMarkedId = userContext.UserId;
        var result = await sender.Send(new LikePostCommand(userBookMarkedId ?? "", postId));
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