using Microsoft.AspNetCore.Http;
using MediaService.Contract.DTOs.MediaDTOs;
using CloudinaryDotNet.Actions;

namespace MediaService.Contract.Infrastructure.Services;

public interface IMediaService
{
    Task<ImageDto> UploadImageAsync(string fileName, IFormFile fileImage);
    Task<List<ImageDto>> UploadImagesAsync(List<IFormFile> fileImages);
    Task<DeletionResult> DeleteFileAsync(string publicId);
    Task<DelResResult> DeleteFilesAsync(string[] publicIds);

}
