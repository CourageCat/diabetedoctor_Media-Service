namespace MediaService.Contract.Common.Messages;

public enum MediaMessage
{
    [Message("Thêm hình ảnh thành công.", "media01")]
    UploadImageSuccessfully,
    [Message("Thêm nhiều hình ảnh thành công.", "media02")]
    UploadImagesSuccessfully,
    [Message("Xóa hình ảnh thành công.", "media03")]
    DeleteImageSuccessfully,
    [Message("Xóa nhiều hình ảnh thành công.", "media04")]
    DeleteImagesSuccessfully,
    [Message("Không tìm thấy hình ảnh!", "media05")]
    ImageNotFoundException,
    [Message("Không tìm thấy bất kì hình ảnh!", "media06")]
    ImagesNotFoundException,
}
