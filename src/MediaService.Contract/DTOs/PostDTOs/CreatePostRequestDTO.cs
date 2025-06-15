using MongoDB.Bson;

namespace MediaService.Contract.DTOs.PostDTOs;
public record CreatePostRequestDTO
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string ContentHtml { get; set; } = string.Empty;
    public IFormFile Image { get; set; }
    public List<string>? References { get; set; } = new List<string>();
    public ObjectId CategoryId { get; set; }
    public string DoctorId { get; set; } = string.Empty;
}
