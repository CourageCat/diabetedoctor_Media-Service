using Microsoft.AspNetCore.Http;
using MediaService.Contract.DTOs.MediaDTOs;

namespace MediaService.Contract.Infrastructure.Services;

public interface IMediaService
{
    Task<ImageDTO> UploadImageAsync(string fileName, IFormFile fileImage);
    Task<List<ImageDTO>> UploadImagesAsync(List<IFormFile> fileImages);
    Task<bool> DeleteFileAsync(string publicId);
}
