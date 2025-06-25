namespace MediaService.Contract.Common.Messages;

public enum MediaMessage
{
    [Message("Thêm hình ảnh thành công.", "media01")]
    UploadImageSuccessfully,
    [Message("Thêm nhiều hình ảnh thành công.", "media02")]
    UploadImagesSuccessfully,
    [Message("Xóa hình ảnh thành công.", "media03")]
    DeleteImageSuccessfully,
    [Message("Không tìm thấy hình ảnh!", "media04")]
    ImageNotFoundException,
}
