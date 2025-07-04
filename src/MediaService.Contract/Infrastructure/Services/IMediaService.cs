using Microsoft.AspNetCore.Http;
using MediaService.Contract.DTOs.MediaDTOs;
using CloudinaryDotNet.Actions;
using Microsoft.AspNetCore.Mvc.Formatters;

namespace MediaService.Contract.Infrastructure.Services;

public interface IMediaService
{
    Task<UploadResult> UploadImageAsync(IFormFile fileImage);
    Task<DelResResult> DeleteFilesAsync(string[] publicIds);

}
