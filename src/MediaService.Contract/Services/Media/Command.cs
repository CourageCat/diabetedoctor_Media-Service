namespace MediaService.Contract.Services.Media;

//public record UploadImagesCommand(List<IFormFile> Images) : ICommand<Success<IEnumerable<MediaResponse>>>;

public class UploadImagesCommand : ICommand<Success<IEnumerable<MediaResponse>>>
{
    public List<IFormFile> Images { get; set; }
}

