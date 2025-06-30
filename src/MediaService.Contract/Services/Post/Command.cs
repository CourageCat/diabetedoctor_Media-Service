using MongoDB.Bson;

namespace MediaService.Contract.Services.Post;

public record CreatePostCommand(
    string Title,
    string Content,
    string ContentHtml,
    IFormFile Thumbnail,
    List<string> CategoryIds,
    List<string> Images,
    string ModeratorId,
    string DoctorId,
    bool IsDraft) : ICommand<Success>;
public record PublishPostCommand(
    ObjectId Id) : ICommand<Success>;
public record ReviewPostCommand(
    ObjectId Id, bool IsApproved, string? ReasonRejected) : ICommand<Success>;