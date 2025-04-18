namespace MediaService.Contract.Common.Messages;

public enum CategoryMessage
{
    [Message("Tên thể loại đã tồn tại!", "category01")]
    CategoryNameExistException,

    [Message("Tạo thể loại thành công.", "category02")]
    CreateCategorySuccessfully,

    [Message("Tất cả thể loại: ", "category03")]
    GetAllCategoriesSuccessfully,

    [Message("Không tìm thấy thể loại! ", "category03")]
    CategoryNotFoundException,

    [Message("Chi tiết của thể loại: ", "category04")]
    GetCategoryByIdSuccessfully,

    [Message("Xóa thể loại thành công. ", "category05")]
    DeleteCategorySuccessfully,

    [Message("Cập nhật thể loại thành công. ", "category06")]
    UpdateCategorySuccessfully,
}
