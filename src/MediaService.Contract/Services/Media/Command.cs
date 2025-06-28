using MediaService.Contract.DTOs.MediaDTOs;
using MongoDB.Bson;

namespace MediaService.Contract.Services.Media;

//public record UploadImagesCommand(List<IFormFile> Images) : ICommand<Success<IEnumerable<MediaResponse>>>;

public class UploadImageCommand : ICommand<Success<MediaResponse>>
{
    public IFormFile Image { get; set; }
}

public class UploadImagesCommand : ICommand<Success<IEnumerable<MediaResponse>>>
{
    public List<ImageRequestDto> Images { get; set; }
}

public class DeleteImageCommand : ICommand<Success>
{
    public ObjectId ImageId { get; set; }
}

public class DeleteImagesCommand : ICommand<Success>
{
    public List<string> ImageIds { get; set; } = default!;
}

