namespace MediaService.Contract.Common.Messages;

public enum BookMarkMessage
{
    [Message("Thêm bài viết vào danh sách yêu thích thành công.", "bookmark01")]
    BookmarkedSuccessfully,
    [Message("Xóa bài viết khỏi danh sách yêu thích thành công.", "bookmark02")]
    UnBookmarkedSuccessfully,
    [Message("Xóa toàn bộ bài viết khỏi danh sách yêu thích thành công.", "bookmark03")]
    RemoveAllPostsFromBookMarkSuccessfully,
    [Message("Toàn bộ bài viết từ danh sách yêu thích: ", "bookmark04")]
    GetAllPostsFromBookMarkSuccessfully,  
}
