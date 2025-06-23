using MediaService.Contract.DTOs.MediaDTOs;

namespace MediaService.Contract.Services.Media;

//public record UploadImagesCommand(List<IFormFile> Images) : ICommand<Success<IEnumerable<MediaResponse>>>;

public class UploadImageCommand : ICommand<Success<MediaResponse>>
{
    public IFormFile Image { get; set; }
}

public class UploadImagesCommand : ICommand<Success<IEnumerable<MediaResponse>>>
{
    public List<ImageRequestDTO> Images { get; set; }
}

