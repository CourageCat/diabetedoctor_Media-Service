using Microsoft.AspNetCore.Http;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using MediaService.Contract.DTOs.MediaDTOs;

namespace MediaService.Infrastructure.Services;

public class MediaService : IMediaService
{
    private readonly CloudinarySetting _cloudinarySetting;
    private readonly Cloudinary _cloudinary;
    public MediaService(IOptions<CloudinarySetting> cloudinaryConfig)
    {
        var account = new Account(cloudinaryConfig.Value.CloudName,
            cloudinaryConfig.Value.ApiKey,
            cloudinaryConfig.Value.ApiSecret);

        _cloudinary = new Cloudinary(account);
        _cloudinarySetting = cloudinaryConfig.Value;
    }

    public async Task<DeletionResult> DeleteFileAsync(string publicId)
    {
        var deletionParams = new DeletionParams(publicId);
        var result = await _cloudinary.DestroyAsync(deletionParams);
        return result;
    }

    public async Task<DelResResult> DeleteFilesAsync(string[] publicIds)
    {
        var result = await _cloudinary.DeleteResourcesAsync(publicIds);
        return result;
    }

    public async Task<ImageDto> UploadImageAsync(string fileName, IFormFile fileImage)
    {
        var isImage = fileImage.ContentType.StartsWith("image");
        var fileExtension = Path.GetExtension(fileName); // Get the file extension
        var fileBaseName = Path.GetFileNameWithoutExtension(fileName); // Get filename without extension

        UploadResult uploadResult;

        if (isImage)
        {
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileImage.OpenReadStream()),
                Folder = _cloudinarySetting.Folder,
                Overwrite = true,
            };
            uploadResult = await _cloudinary.UploadAsync(uploadParams);
        }
        else
        {
            var safeFileName = $"{fileBaseName.Replace(" ", "-")}{fileExtension}"; // Replace spaces with hyphens
            var uploadParams = new RawUploadParams
            {
                File = new FileDescription(fileName, fileImage.OpenReadStream()),
                Folder = _cloudinarySetting.Folder,
                Overwrite = true,
                PublicId = safeFileName
            };
            uploadResult = await _cloudinary.UploadAsync(uploadParams);
        }

        if (uploadResult?.StatusCode != System.Net.HttpStatusCode.OK) return null;

        // Construct the correct download URL with the file extension
        var fileUrl = $"{uploadResult.SecureUrl.AbsoluteUri}";

        return new ImageDto(fileUrl, uploadResult.PublicId);
    }

    public async Task<List<ImageDto>> UploadImagesAsync(List<IFormFile> fileImages)
    {
        var imageDtoList = new List<ImageDto>();

        foreach (var fileImage in fileImages)
        {
            var fileName = fileImage.FileName;

            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(fileName, fileImage.OpenReadStream()),
                Folder = _cloudinarySetting.Folder,
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);

            if (uploadResult?.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var imageUrl = uploadResult.Url.AbsoluteUri;
                var imageId = uploadResult.PublicId;

                imageDtoList.Add(new ImageDto(imageUrl, imageId));
            }
        }

        return imageDtoList;
    }
}
