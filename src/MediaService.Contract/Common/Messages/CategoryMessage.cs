namespace MediaService.Contract.Common.Messages;

public enum CategoryMessage
{
    [Message("Tên thể loại đã tồn tại!", "category01")]
    CategoryNameExistException,

    [Message("Tạo thể loại thành công.", "category02")]
    CreateCategorySuccessfully,

    [Message("Tất cả thể loại:", "category03")]
    GetAllCategoriesSuccessfully,
    [Message("Tất cả thể loại có số lượng bài viết cao nhất:", "category04")]
    GetTopPostCategoriesSuccessfully,

    [Message("Không tìm thấy thể loại!", "category05")]
    CategoryNotFoundException,
    [Message("Không tìm thấy các thể loại đã chọn!", "category06")]
    CategoriesNotFoundException,

    [Message("Chi tiết của thể loại:", "category07")]
    GetCategoryByIdSuccessfully,

    [Message("Xóa thể loại thành công.", "category08")]
    DeleteCategorySuccessfully,

    [Message("Cập nhật thể loại thành công.", "category09")]
    UpdateCategorySuccessfully,
}
