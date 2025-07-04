namespace MediaService.Contract.Common.Messages;

public enum MediaMessage
{
    [Message("Thêm hình ảnh thành công.", "media_01")]
    UploadImageSuccessfully,
    [Message("Thêm nhiều hình ảnh thành công.", "media_02")]
    UploadImagesSuccessfully,
    [Message("Xóa hình ảnh thành công.", "media_03")]
    DeleteImageSuccessfully,
    [Message("Xóa nhiều hình ảnh thành công.", "media_04")]
    DeleteImagesSuccessfully,
    
    [Message("Không tìm thấy hình ảnh!", "media_error_01")]
    ImageNotFoundException,
    [Message("Không tìm thấy bất kì hình ảnh!", "media_error_02")]
    ImagesNotFoundException,
    [Message("Thêm hình ảnh thất bại!", "media_error_03")]
    UploadImagesFailedException,
}
