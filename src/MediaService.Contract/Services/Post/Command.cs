using MongoDB.Bson;

namespace MediaService.Contract.Services.Post;

public record CreatePostCommand(string ModeratorId) : ICommand<Success<PostCreatedResponse>>;

public record UpdatePostCommand(
    ObjectId Id,
    string? Title,
    string? Content,
    string? ContentHtml,
    IFormFile? Thumbnail,
    List<string>? CategoryIds,
    List<string>? Images,
    string ModeratorId,
    string? DoctorId,
    bool IsDraft) : ICommand<Success>;

public record ReviewPostCommand(
    ObjectId Id, bool IsApproved, string? ReasonRejected) : ICommand<Success>;