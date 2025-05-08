namespace MediaService.Contract.DTOs.PostDTOs;
public record CreatePostRequestDTO
{
    public string Title { get; set; }
    public string Content { get; set; }
    public string ContentHtml { get; set; }
    public IFormFile Image { get; set; }
    public List<string>? References { get; set; }
    public string CategoryId { get; set; }
}
