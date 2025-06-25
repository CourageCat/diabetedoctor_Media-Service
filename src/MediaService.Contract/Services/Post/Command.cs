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
    string DoctorId) : ICommand<Success>;