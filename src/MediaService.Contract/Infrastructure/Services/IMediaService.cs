using Microsoft.AspNetCore.Http;
using MediaService.Contract.DTOs.MediaDTOs;
using CloudinaryDotNet.Actions;

namespace MediaService.Contract.Infrastructure.Services;

public interface IMediaService
{
    Task<ImageDTO> UploadImageAsync(string fileName, IFormFile fileImage);
    Task<List<ImageDTO>> UploadImagesAsync(List<IFormFile> fileImages);
    Task<DeletionResult> DeleteFileAsync(string publicId);
    Task<DelResResult> DeleteFilesAsync(string[] publicIds);

}
