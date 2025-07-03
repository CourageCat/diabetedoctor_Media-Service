using MongoDB.Bson;

namespace MediaService.Contract.Services.Post;

public record CreateDraftPostCommand(string ModeratorId) : ICommand<Success<PostCreatedResponse>>;
public record UpdateDraftPostCommand(
    ObjectId Id,
    string Content,
    string ContentHtml,
    string ModeratorId,
    List<string> Images) : ICommand<Success>;

public record CreatePostCommand(
    ObjectId Id,
    string Title,
    string Content,
    string ContentHtml,
    IFormFile Thumbnail,
    List<string> CategoryIds,
    List<string> Images,
    string ModeratorId,
    string DoctorId) : ICommand<Success>;

public record ReviewPostCommand(
    ObjectId Id, bool IsApproved, string? ReasonRejected) : ICommand<Success>;
    
public record DeletePostCommand(
    ObjectId Id, string ModeratorId) : ICommand<Success>;