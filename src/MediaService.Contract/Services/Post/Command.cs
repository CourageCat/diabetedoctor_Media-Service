using MongoDB.Bson;

namespace MediaService.Contract.Services.Post;
public record CreatePostCommand(string Title, string Content, string ContentHtml, IFormFile Image, List<string> CategoryIds, List<string> ImageIds, string ModeratorId, string DoctorId) : ICommand;