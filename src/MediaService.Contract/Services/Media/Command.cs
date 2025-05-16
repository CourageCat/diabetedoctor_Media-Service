namespace MediaService.Contract.Services.Media;

//public record UploadImagesCommand(List<IFormFile> Images) : ICommand<Success<IEnumerable<MediaResponse>>>;

public class UploadImagesCommand : ICommand<Success<MediaResponse>>
{
    public IFormFile Image { get; set; }
}

